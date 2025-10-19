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
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }


        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Entities.GetContext().Users.Any(u => u.Email == email))
            {
                MessageBox.Show("Этот Email уже зарегистрирован!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Users newUser = new Users
            {
                FullName = fullName,
                Email = email,
                Password = password,
                Role = "User" 
            };

            Entities.GetContext().Users.Add(newUser);
            Entities.GetContext().SaveChanges();

            MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
        private void TxtFullName_TextChanged(object sender, TextChangedEventArgs e)
        {
            PlaceholderFullName.Visibility = string.IsNullOrWhiteSpace(txtFullName.Text) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TxtEmail_TextChanged(object sender, TextChangedEventArgs e)
        {
            PlaceholderEmail.Visibility = string.IsNullOrWhiteSpace(txtEmail.Text) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PlaceholderPassword.Visibility = string.IsNullOrWhiteSpace(txtPassword.Password) ? Visibility.Visible : Visibility.Collapsed;
        }



        private void BtnBack_Click(object sender, RoutedEventArgs e)
            {
                this.Close(); 
            }
        }
    }


