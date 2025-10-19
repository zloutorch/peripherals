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
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
        }
        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new Entities())
            {
                
                var order = context.Orders
                    .Where(o => o.UserId == Manager.CurrentUser.Id)
                    .OrderByDescending(o => o.OrderDate)
                    .FirstOrDefault();

                if (order == null)
                {
                    MessageBox.Show("Ошибка: заказ не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                var orderDetails = context.OrderDetails.Where(od => od.OrderId == order.Id).ToList();
                foreach (var detail in orderDetails)
                {
                    var product = context.Products.FirstOrDefault(p => p.Id == detail.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= detail.Quanity;
                    }
                }

                context.SaveChanges(); 

                
                Deliveries delivery = new Deliveries
                {
                    OrderId = order.Id,
                    DeliveryAddress = txtAddress.Text.Trim(),
                    DeliveryStatus = "Ожидается отправка",
                    DeliveryDate = DateTime.Now
                };

                context.Deliveries.Add(delivery);
                context.SaveChanges(); 
            }

            MessageBox.Show("Ваш заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            CartManager.ClearCart(); 
            Manager.MainFrame.Navigate(new UserServicePage());
        }



        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }

    }
}
