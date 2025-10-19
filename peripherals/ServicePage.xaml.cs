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
    /// Логика взаимодействия для ServicePage.xaml
    /// </summary>
    public partial class ServicePage : Page
    {
        public ServicePage()
        {
            InitializeComponent();
            dGridService.ItemsSource = Entities.GetContext().Products.ToList();
           
        }

        private void NavigateToAddServicePage(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddServicePage(null));
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddServicePage(null));
        }


       
        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            if (dGridService.SelectedItem is Products selectedService)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить {selectedService.Name}?",
                                    "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var context = Entities.GetContext();

                    
                    var productToDelete = context.Products.FirstOrDefault(p => p.Id == selectedService.Id);

                    if (productToDelete != null)
                    {
                        context.Products.Remove(productToDelete);
                        context.SaveChanges();

                        dGridService.ItemsSource = null;
                        dGridService.ItemsSource = context.Products.ToList();
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден в базе данных!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = (sender as Button).DataContext as Products;

            if (selectedProduct != null)
                Manager.MainFrame.Navigate(new AddServicePage(selectedProduct));
            else
                MessageBox.Show("Выберите товар для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if  (Visibility == Visibility.Visible) 
                dGridService.ItemsSource = Entities.GetContext().Products.ToList();
        }
    }
}