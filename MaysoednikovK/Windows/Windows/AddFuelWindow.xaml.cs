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
    /// Логика взаимодействия для AddFuelWindow.xaml
    /// </summary>
    public partial class AddFuelWindow : Window
    {
        public event EventHandler FuelAdded;
        private int? _currentUserId;

        public class EquipmentItem
        {
            public int EquipmentID { get; set; }
            public string Name { get; set; }
        }

        public class FuelTypeItem
        {
            public int FuelTypeID { get; set; }
            public string FuelTypeName { get; set; }
        }

        public AddFuelWindow(int? userId = null)
        {
            InitializeComponent();
            _currentUserId = userId;
            dpFuelDate.SelectedDate = DateTime.Now;
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    // Загрузка техники
                    var equipmentList = context.MEquipment
                        .Where(e => e.IsActive == true)
                        .Select(e => new EquipmentItem
                        {
                            EquipmentID = e.EquipmentID,
                            Name = e.StateNumber
                        })
                        .ToList();

                    cbEquipment.ItemsSource = equipmentList;
                    cbEquipment.DisplayMemberPath = "Name";
                    cbEquipment.SelectedValuePath = "EquipmentID";

                    if (cbEquipment.Items.Count > 0)
                        cbEquipment.SelectedIndex = 0;

                    // Загрузка типов топлива
                    var fuelTypesList = context.MFuelTypes
                        .Select(f => new FuelTypeItem
                        {
                            FuelTypeID = f.FuelTypeID,
                            FuelTypeName = f.FuelTypeName
                        })
                        .ToList();

                    cbFuelType.ItemsSource = fuelTypesList;
                    cbFuelType.DisplayMemberPath = "FuelTypeName";
                    cbFuelType.SelectedValuePath = "FuelTypeID";

                    if (cbFuelType.Items.Count > 0)
                        cbFuelType.SelectedIndex = 0;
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
                if (cbEquipment.SelectedValue == null)
                {
                    txtError.Text = "Выберите технику";
                    return;
                }

                if (dpFuelDate.SelectedDate == null)
                {
                    txtError.Text = "Выберите дату заправки";
                    return;
                }

                if (cbFuelType.SelectedValue == null)
                {
                    txtError.Text = "Выберите тип топлива";
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    txtError.Text = "Введите корректный объем топлива";
                    return;
                }

                if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost <= 0)
                {
                    txtError.Text = "Введите корректную стоимость";
                    return;
                }

                using (var context = new TechAccountingDBEntities())
                {
                    var fuelRecord = new MFuelRecords
                    {
                        EquipmentID = (int)cbEquipment.SelectedValue,
                        FuelDate = dpFuelDate.SelectedDate.Value,
                        FuelTypeID = (int)cbFuelType.SelectedValue,
                        Amount = amount,
                        Cost = cost,
                        OperatorID = _currentUserId,
                        CreatedAt = DateTime.Now
                    };

                    context.MFuelRecords.Add(fuelRecord);
                    context.SaveChanges();
                }

                MessageBox.Show("Заправка успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                FuelAdded?.Invoke(this, EventArgs.Empty);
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
    }
}