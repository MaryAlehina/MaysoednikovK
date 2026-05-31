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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MaysoednikovK.Windows.Pages
{
    /// <summary>
    /// Логика взаимодействия для RepairsPage.xaml
    /// </summary>
    public partial class RepairsPage : Page
    {
        private int? _currentUserId;

        public class EquipmentItem
        {
            public int EquipmentID { get; set; }
            public string Name { get; set; }
        }

        public class RepairItem
        {
            public string Technique { get; set; }
            public string Date { get; set; }
            public string Description { get; set; }
            public string Cost { get; set; }
        }

        public RepairsPage(int? userId = null)
        {
            InitializeComponent();
            _currentUserId = userId;
            LoadComboBox();
            LoadRepairsData();
        }

        private void LoadComboBox()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var equipmentList = new List<EquipmentItem>();

                    // Получаем всю технику
                    var allEquipment = context.MEquipment
                        .Where(e => e.IsActive == true)
                        .ToList();

                    foreach (var eq in allEquipment)
                    {
                        // Получаем модель через отдельный запрос
                        var model = context.MEquipmentModels
                            .FirstOrDefault(m => m.ModelID == eq.ModelID);

                        string modelName = model != null ? model.ModelName : "Неизвестно";

                        equipmentList.Add(new EquipmentItem
                        {
                            EquipmentID = eq.EquipmentID,
                            Name = modelName + " (" + eq.StateNumber + ")"
                        });
                    }

                    cbTechnique.ItemsSource = equipmentList;
                    cbTechnique.DisplayMemberPath = "Name";
                    cbTechnique.SelectedValuePath = "EquipmentID";

                    if (cbTechnique.Items.Count > 0)
                        cbTechnique.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки техники: {ex.Message}", "Ошибка");
            }
        }

        private void LoadRepairsData()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var items = new List<RepairItem>();

                    var repairsList = context.MRepairs
                        .OrderByDescending(r => r.RepairDate)
                        .Take(20)
                        .ToList();

                    foreach (var repair in repairsList)
                    {
                        // Получаем технику
                        var equipment = context.MEquipment
                            .FirstOrDefault(e => e.EquipmentID == repair.EquipmentID);

                        string techniqueName = "Неизвестно";
                        if (equipment != null)
                        {
                            var model = context.MEquipmentModels
                                .FirstOrDefault(m => m.ModelID == equipment.ModelID);
                            string modelName = model != null ? model.ModelName : "Неизвестно";
                            techniqueName = modelName + " (" + equipment.StateNumber + ")";
                        }

                        items.Add(new RepairItem
                        {
                            Technique = techniqueName,
                            Date = repair.RepairDate.ToString("dd.MM.yyyy"),
                            Description = repair.Description ?? "Нет описания",
                            Cost = repair.Cost.ToString("N0") + " ₽"
                        });
                    }

                    dgRepairs.ItemsSource = items;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ремонтов: {ex.Message}", "Ошибка");
            }
        }

        private void btnSaveRepair_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (cbTechnique.SelectedValue == null)
                {
                    MessageBox.Show("Выберите технику", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpRepairDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату ремонта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbDescription.Text))
                {
                    MessageBox.Show("Введите описание ремонта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(tbCost.Text, out decimal cost) || cost < 0)
                {
                    MessageBox.Show("Введите корректную стоимость", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (var context = new TechAccountingDBEntities())
                {
                    // 1. Добавляем запись о ремонте
                    var repair = new MRepairs
                    {
                        EquipmentID = (int)cbTechnique.SelectedValue,
                        RepairDate = dpRepairDate.SelectedDate.Value,
                        Description = tbDescription.Text,
                        Cost = cost,
                        OperatorID = _currentUserId,
                        CreatedAt = DateTime.Now
                    };

                    context.MRepairs.Add(repair);

                    // 2. Обновляем статус техники на "В ремонте"
                    // Ищем статус "В ремонте" в таблице статусов
                    var repairStatus = context.MEquipmentStatuses
                        .FirstOrDefault(s => s.StatusName == "В ремонте");

                    if (repairStatus != null)
                    {
                        

                        
                    }
                    else
                    {
                        
                    }

                    // Сохраняем изменения
                    int result = context.SaveChanges();

                    if (result > 0)
                    {
                        MessageBox.Show("Запись о ремонте добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadRepairsData();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n{ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            dpRepairDate.SelectedDate = DateTime.Now;
            tbDescription.Text = "";
            tbCost.Text = "0";
            if (cbTechnique.Items.Count > 0)
                cbTechnique.SelectedIndex = 0;
        }
    }
}