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
    /// Логика взаимодействия для DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    int totalEquipment = context.MEquipment.Count(e => e.IsActive == true);
                    int activeEquipment = context.MEquipment.Count(e => e.StatusID == 1 && e.IsActive == true);
                    int inRepair = context.MEquipment.Count(e => e.StatusID == 3 && e.IsActive == true);

                    txtTotalEquipment.Text = $"Ед. техники: {totalEquipment}";
                    txtActiveEquipment.Text = $"В работе: {activeEquipment}";
                    txtInRepair.Text = $"В ремонте: {inRepair}";
                }
            }
            catch (Exception ex)
            {
                txtTotalEquipment.Text = $"Ед. техники: Ошибка";
                System.Windows.MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка");
            }
        }
    }
}