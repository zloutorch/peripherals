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

namespace peripherals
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


        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();
           
            if (email == "admin" && password == "admin123")
            {
                MessageBox.Show("Добро пожаловать в админ-панель!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                MainWindow adminWindow = new MainWindow();
                adminWindow.Show();
                this.Close();
                return;
            }
            var user = Entities.GetContext().Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                Manager.CurrentUser = user; 

                MessageBox.Show($"Добро пожаловать, {user.FullName}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                if (user.Role == "Admin")
                {
                    MainWindow adminWindow = new MainWindow();
                    adminWindow.Show();
                }
                else
                {
                    UserWindow userWindow = new UserWindow();
                    userWindow.Show();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный Email или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void TxtEmail_TextChanged(object sender, TextChangedEventArgs e)
        {
            PlaceholderEmail.Visibility = string.IsNullOrWhiteSpace(txtEmail.Text) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PlaceholderPassword.Visibility = string.IsNullOrWhiteSpace(txtPassword.Password) ? Visibility.Visible : Visibility.Collapsed;
        }



        private void BtnRegister_Click_1(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
    
    }

