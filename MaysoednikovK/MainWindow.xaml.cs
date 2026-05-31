using MaysoednikovK.Windows.Pages;
using MaysoednikovK.Windows.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MaysoednikovK
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _userRole;
        private string _username;
        private int? _currentUserId;

        public MainWindow(string role, string username, int? userId = null)
        {
            InitializeComponent();
            _userRole = role;
            _username = username;
            _currentUserId = userId;
            txtUserInfo.Text = $"Пользователь: {username} ({role})";

            ConfigureAccessByRole();
            MainFrame.Navigate(new DashboardPage());
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ConfigureAccessByRole()
        {
            if (_userRole == "Менеджер")
            {
                btnRepairs.IsEnabled = false;
                btnMaintenance.IsEnabled = false;
                ToolTipService.SetToolTip(btnRepairs, "Доступно только администратору и механику");
                ToolTipService.SetToolTip(btnMaintenance, "Доступно только администратору и механику");
            }
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void btnTechnique_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TechniquePage(_userRole, _currentUserId));
        }

        private void btnRepairs_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RepairsPage(_currentUserId));
        }

        private void btnMaintenance_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MaintenancePage());
        }

        private void btnFuel_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new FuelPage(_currentUserId));
        }
    }
}