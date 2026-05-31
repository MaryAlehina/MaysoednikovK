using MaysoednikovK.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            cbPosition.SelectedIndex = 1; // По умолчанию "Механик"

            // Добавляем обработчик для кнопки регистрации
            btnRegister.Click += btnRegister_Click;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Сбор данных
                string fullName = txtFullName.Text.Trim();
                string position = (cbPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;

                // Валидация ФИО
                if (string.IsNullOrEmpty(fullName))
                {
                    txtError.Text = "Введите ФИО";
                    return;
                }

                if (fullName.Split(' ').Length < 2)
                {
                    txtError.Text = "Введите полное ФИО (Фамилия Имя Отчество)";
                    return;
                }

                // Валидация должности
                if (string.IsNullOrEmpty(position))
                {
                    txtError.Text = "Выберите должность";
                    return;
                }

                // Валидация телефона
                if (string.IsNullOrEmpty(phone))
                {
                    txtError.Text = "Введите телефон";
                    return;
                }

                // Очистка телефона от лишних символов
                string cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

                if (!Regex.IsMatch(cleanPhone, @"^\+7\d{10}$") && !Regex.IsMatch(cleanPhone, @"^8\d{10}$") && !Regex.IsMatch(cleanPhone, @"^7\d{10}$"))
                {
                    txtError.Text = "Телефон должен быть в формате +7XXXXXXXXXX или 8XXXXXXXXXX";
                    return;
                }

                // Приводим телефон к единому формату +7XXXXXXXXXX
                if (cleanPhone.StartsWith("8"))
                {
                    cleanPhone = "+7" + cleanPhone.Substring(1);
                }
                else if (cleanPhone.StartsWith("7") && !cleanPhone.StartsWith("+7"))
                {
                    cleanPhone = "+" + cleanPhone;
                }

                // Валидация email
                if (string.IsNullOrEmpty(email))
                {
                    txtError.Text = "Введите email";
                    return;
                }

                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    txtError.Text = "Введите корректный email (пример: user@mail.ru)";
                    return;
                }

                // Валидация логина
                if (string.IsNullOrEmpty(username))
                {
                    txtError.Text = "Введите логин";
                    return;
                }

                if (username.Length < 3)
                {
                    txtError.Text = "Логин должен содержать не менее 3 символов";
                    return;
                }

                if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
                {
                    txtError.Text = "Логин может содержать только буквы латиницы, цифры и символ подчеркивания";
                    return;
                }

                // Валидация пароля
                if (string.IsNullOrEmpty(password))
                {
                    txtError.Text = "Введите пароль";
                    return;
                }

                if (password.Length < 6)
                {
                    txtError.Text = "Пароль должен содержать не менее 6 символов";
                    return;
                }

                if (!Regex.IsMatch(password, @"[0-9]"))
                {
                    txtError.Text = "Пароль должен содержать хотя бы одну цифру";
                    return;
                }

                if (!Regex.IsMatch(password, @"[a-zA-Z]"))
                {
                    txtError.Text = "Пароль должен содержать хотя бы одну букву";
                    return;
                }

                // Проверка совпадения паролей
                if (password != confirmPassword)
                {
                    txtError.Text = "Пароли не совпадают";
                    return;
                }

                // Сохранение в базу данных
                using (var context = new TechAccountingDBEntities())
                {
                    // Проверка на существующий логин
                    if (context.MUsers.Any(u => u.Username == username))
                    {
                        txtError.Text = "Пользователь с таким логином уже существует";
                        return;
                    }

                    // Проверка на существующий email
                    if (context.MUsers.Any(u => u.Email == email))
                    {
                        txtError.Text = "Пользователь с таким email уже существует";
                        return;
                    }

                    // Создание нового пользователя
                    var newUser = new MUsers
                    {
                        FullName = fullName,
                        Position = position,
                        Phone = cleanPhone,
                        Email = email,
                        Username = username,
                        PasswordHash = password,
                        Role = position,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    };

                    context.MUsers.Add(newUser);
                    context.SaveChanges();
                }

                // Успешная регистрация
                MessageBox.Show($"Регистрация успешна!\n\n" +
                              $"Данные пользователя:\n" +
                              $"ФИО: {fullName}\n" +
                              $"Должность: {position}\n" +
                              $"Логин: {username}\n" +
                              $"Телефон: {cleanPhone}\n" +
                              $"Email: {email}",
                              "Успешно",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // Возврат на окно авторизации
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                txtError.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}