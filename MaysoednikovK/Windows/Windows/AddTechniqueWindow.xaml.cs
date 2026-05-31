using MaysoednikovK.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MaysoednikovK.Windows.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddTechniqueWindow.xaml
    /// </summary>
    public partial class AddTechniqueWindow : Window
    {
        public event EventHandler TechniqueAdded;
        private int? _currentUserId;

        public class ModelItem
        {
            public int ModelID { get; set; }
            public string Name { get; set; }
        }

        public class StatusItem
        {
            public int StatusID { get; set; }
            public string StatusName { get; set; }
        }

        public AddTechniqueWindow(int? userId = null)
        {
            InitializeComponent();
            _currentUserId = userId;
            LoadYears();
            LoadComboBoxes();
            dpPurchaseDate.SelectedDate = DateTime.Now;
        }

        private void LoadYears()
        {
            int currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= currentYear - 20; year--)
            {
                cbYear.Items.Add(year.ToString());
            }
            cbYear.SelectedIndex = 0;
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    // Загрузка моделей
                    var modelsList = context.MEquipmentModels
                        .Select(m => new ModelItem
                        {
                            ModelID = m.ModelID,
                            Name = m.ModelName
                        })
                        .ToList();

                    cbModel.ItemsSource = modelsList;
                    cbModel.DisplayMemberPath = "Name";
                    cbModel.SelectedValuePath = "ModelID";

                    // Загрузка статусов
                    var statusesList = context.MEquipmentStatuses
                        .Select(s => new StatusItem
                        {
                            StatusID = s.StatusID,
                            StatusName = s.StatusName
                        })
                        .ToList();

                    cbStatus.ItemsSource = statusesList;
                    cbStatus.DisplayMemberPath = "StatusName";
                    cbStatus.SelectedValuePath = "StatusID";

                    if (cbStatus.Items.Count > 0)
                        cbStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                string stateNumber = txtStateNumber.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(stateNumber))
                {
                    txtError.Text = "Введите государственный номер";
                    return;
                }

                if (cbModel.SelectedValue == null)
                {
                    txtError.Text = "Выберите модель";
                    return;
                }

                string factoryNumber = txtFactoryNumber.Text.Trim();
                if (string.IsNullOrEmpty(factoryNumber))
                {
                    txtError.Text = "Введите заводской номер";
                    return;
                }

                if (cbYear.SelectedItem == null)
                {
                    txtError.Text = "Выберите год выпуска";
                    return;
                }

                if (dpPurchaseDate.SelectedDate == null)
                {
                    txtError.Text = "Выберите дату покупки";
                    return;
                }

                if (!decimal.TryParse(txtHours.Text, out decimal hours))
                {
                    txtError.Text = "Введите корректное значение моточасов";
                    return;
                }

                if (cbStatus.SelectedValue == null)
                {
                    txtError.Text = "Выберите статус";
                    return;
                }

                using (var context = new TechAccountingDBEntities())
                {
                    // Проверка уникальности госномера
                    var existing = context.MEquipment
                        .FirstOrDefault(eq => eq.StateNumber == stateNumber);

                    if (existing != null)
                    {
                        txtError.Text = "Техника с таким госномером уже существует";
                        return;
                    }

                    // Создаем новую технику
                    var equipment = new MEquipment
                    {
                        StateNumber = stateNumber,
                        ModelID = (int)cbModel.SelectedValue,
                        FactoryNumber = factoryNumber,
                        ManufactureYear = int.Parse(cbYear.SelectedItem.ToString()),
                        PurchaseDate = dpPurchaseDate.SelectedDate.Value,
                        InitialHours = hours,
                        CurrentHours = hours,
                        InitialMileage = 0,
                        CurrentMileage = 0,
                        StatusID = (int)cbStatus.SelectedValue,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _currentUserId,
                        IsActive = true
                    };

                    context.MEquipment.Add(equipment);
                    context.SaveChanges();
                }

                MessageBox.Show("Техника успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                TechniqueAdded?.Invoke(this, EventArgs.Empty);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
                txtError.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void cbType_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}