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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            dGridCart.ItemsSource = CartManager.CartItems.ToList();
        }
        private void BtnRemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = (sender as Button).DataContext as Products;
            if (selectedProduct != null)
            {
                CartManager.RemoveFromCart(selectedProduct);
                dGridCart.ItemsSource = CartManager.CartItems;

            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine($"Товаров в корзине: {CartManager.CartItems.Count}");

            if (!CartManager.CartItems.Any())
            {
                MessageBox.Show("Ваша корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new Entities())
            {
                // Создаем новый заказ
                var order = new Orders
                {
                    UserId = Manager.CurrentUser.Id,
                    OrderDate = DateTime.Now,
                    Status = "В пути",
                    TotalAmount = CartManager.CartItems.Sum(p => p.Price)
                };

                context.Orders.Add(order);
                context.SaveChanges(); 

                
                foreach (var item in CartManager.CartItems)
                {
                    var orderDetail = new OrderDetails
                    {
                        OrderId = order.Id, 
                        ProductId = item.Id, 
                        Quanity = 1, 
                        UnitPrice = item.Price 
                    };

                    context.OrderDetails.Add(orderDetail);
                }

                context.SaveChanges(); 
            }

           
            CartManager.CartItems.Clear();

          
            Manager.MainFrame.Navigate(new CheckoutPage());
        }



        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
       
            
            var selectedProduct = button?.CommandParameter  as Products;

            if (selectedProduct != null)
            {
                CartManager.RemoveFromCart(selectedProduct); 
                dGridCart.ItemsSource = null;
                dGridCart.ItemsSource = CartManager.CartItems;
                dGridCart.Items.Refresh(); 

            }
        }

    }
}
   
