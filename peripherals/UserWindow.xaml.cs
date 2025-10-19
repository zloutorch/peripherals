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
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        public UserWindow()
        {
            InitializeComponent();
            Manager.MainFrame = UserFrame;
            UserFrame.Navigate(new UserServicePage()); // Открываем список товаров без кнопок удаления и добавления
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            UserFrame.Navigate(new CartPage()); // Переход в корзину
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            UserFrame.Navigate (new ProfilePage());
        }
    }
}
        
