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
    /// Логика взаимодействия для MaintenancePage.xaml
    /// </summary>
    public partial class MaintenancePage : Page
    {
        public class MaintenanceItem
        {
            public string StateNumber { get; set; }
            public string Model { get; set; }
            public string LastMaintenance { get; set; }
            public string HoursSince { get; set; }
            public string Status { get; set; }
            public Brush RowColor { get; set; }
            public Brush TextColor { get; set; }
        }

        public MaintenancePage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var items = new List<MaintenanceItem>();

                    // Получаем всю активную технику
                    var equipmentList = context.MEquipment
                        .Where(e => e.IsActive == true)
                        .ToList();

                    foreach (var equipment in equipmentList)
                    {
                        // Получаем модель техники
                        var model = context.MEquipmentModels
                            .FirstOrDefault(m => m.ModelID == equipment.ModelID);

                        string modelName = model != null ? model.ModelName : "Неизвестно";

                        // Получаем последнее ТО
                        var lastMaintenance = context.MMaintenance
                            .Where(m => m.EquipmentID == equipment.EquipmentID)
                            .OrderByDescending(m => m.MaintenanceDate)
                            .FirstOrDefault();

                        string lastDate = "Нет данных";
                        decimal currentHours = equipment.CurrentHours ?? 0;
                        string hoursSince = "0 ч";
                        string status = "ИСПРАВНА";
                        Brush rowColor = new SolidColorBrush(Color.FromRgb(76, 175, 80)); // зеленый
                        Brush textColor = new SolidColorBrush(Colors.Black);

                        if (lastMaintenance != null)
                        {
                            lastDate = lastMaintenance.MaintenanceDate.ToString("dd.MM.yyyy");
                            decimal lastHours = lastMaintenance.CurrentHoursAtMaintenance;
                            decimal hoursDiff = currentHours - lastHours;
                            hoursSince = hoursDiff.ToString("F0") + " ч";

                            if (hoursDiff >= 500)
                            {
                                status = "ТО ПРОСРОЧЕНО";
                                rowColor = new SolidColorBrush(Color.FromRgb(255, 107, 107)); // красный
                                textColor = new SolidColorBrush(Colors.White);
                            }
                            else if (hoursDiff >= 450)
                            {
                                status = "ТРЕБУЕТСЯ ТО";
                                rowColor = new SolidColorBrush(Color.FromRgb(240, 185, 11)); // желтый
                                textColor = new SolidColorBrush(Colors.Black);
                            }
                        }

                        items.Add(new MaintenanceItem
                        {
                            StateNumber = equipment.StateNumber,
                            Model = modelName,
                            LastMaintenance = lastDate,
                            HoursSince = hoursSince,
                            Status = status,
                            RowColor = rowColor,
                            TextColor = textColor
                        });
                    }

                    dgMaintenance.ItemsSource = items;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных ТО: {ex.Message}", "Ошибка");
            }
        }

        private void dgMaintenance_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var item = e.Row.DataContext as MaintenanceItem;
            if (item != null)
            {
                e.Row.Background = item.RowColor;
                e.Row.Foreground = item.TextColor;
            }
        }
    }
}