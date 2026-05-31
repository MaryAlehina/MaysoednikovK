using MaysoednikovK.Model;
using MaysoednikovK.Windows.Windows;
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
    /// Логика взаимодействия для TechniquePage.xaml
    /// </summary>
    public partial class TechniquePage : Page
    {
        private string _userRole;
        private int? _currentUserId;

        public class TechniqueItem
        {
            public string StateNumber { get; set; }
            public string Model { get; set; }
            public string Status { get; set; }
            public string Hours { get; set; }
            public string LastMaintenance { get; set; }
        }

        public TechniquePage(string userRole, int? userId = null)
        {
            InitializeComponent();
            _userRole = userRole;
            _currentUserId = userId;

            if (_userRole == "Менеджер")
            {
                btnAddTechnique.Visibility = Visibility.Collapsed;
            }

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var items = new List<TechniqueItem>();

                    var equipmentList = context.MEquipment
                        .Where(e => e.IsActive == true)
                        .ToList();

                    foreach (var equipment in equipmentList)
                    {
                        var model = context.MEquipmentModels
                            .FirstOrDefault(m => m.ModelID == equipment.ModelID);
                        string modelName = model != null ? model.ModelName : "Неизвестно";

                        var status = context.MEquipmentStatuses
                            .FirstOrDefault(s => s.StatusID == equipment.StatusID);
                        string statusName = status != null ? status.StatusName : "Неизвестно";

                        var lastMaintenance = context.MMaintenance
                            .Where(m => m.EquipmentID == equipment.EquipmentID)
                            .OrderByDescending(m => m.MaintenanceDate)
                            .FirstOrDefault();

                        string lastDate = "Нет данных";
                        if (lastMaintenance != null)
                        {
                            lastDate = lastMaintenance.MaintenanceDate.ToString("dd.MM.yyyy");
                        }

                        items.Add(new TechniqueItem
                        {
                            StateNumber = equipment.StateNumber,
                            Model = modelName,
                            Status = statusName,
                            Hours = (equipment.CurrentHours ?? 0).ToString("N1"),
                            LastMaintenance = lastDate
                        });
                    }

                    dgTechnique.ItemsSource = items;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки техники: {ex.Message}", "Ошибка");
            }
        }

        private void btnAddTechnique_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addWindow = new AddTechniqueWindow(_currentUserId);
                addWindow.Owner = Window.GetWindow(this);
                addWindow.TechniqueAdded += (s, args) =>
                {
                    LoadData();
                };
                addWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна: {ex.Message}", "Ошибка");
            }
        }
    }
}