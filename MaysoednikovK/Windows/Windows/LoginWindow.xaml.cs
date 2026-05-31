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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
       
        public LoginWindow()
        {
            InitializeComponent();
            
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                using (var context = new TechAccountingDBEntities())
                {
                    var user = context.MUsers.FirstOrDefault(u => u.Username == username && u.PasswordHash == password && u.IsActive == true);

                    if (user != null)
                    {
                        MainWindow mainWindow = new MainWindow(user.Role, username, user.UserID);
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        txtError.Text = "Неверный логин или пароль";
                    }
                }
            }
            catch (Exception ex)
            {
                txtError.Text = $"Ошибка подключения к БД: {ex.Message}";
            }
        }

        private void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow RegisterWindow = new RegisterWindow();
            RegisterWindow.Show();
            this.Close();
        }
    }
}