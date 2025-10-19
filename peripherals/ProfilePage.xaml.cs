using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;



namespace peripherals
{
    /// <summary>
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadOrders();
        }

        private void LoadUserInfo()
        {
            if (Manager.CurrentUser != null)
            {
                txtUserName.Text = Manager.CurrentUser.FullName;
                txtUserEmail.Text = Manager.CurrentUser.Email;
            }
            else
            {
                txtUserName.Text = "Неизвестный пользователь";
                txtUserEmail.Text = "Нет данных";
            }
        }

     


private void LoadOrders()
    {
        using (var context = new Entities())
        {
            var orders = context.Orders
                .Where(o => o.UserId == Manager.CurrentUser.Id)
                .Include(o => o.OrderDetails.Select(d => d.Products)) 
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var culture = new CultureInfo("ru-RU"); 

            var orderViewList = orders.Select(o => new
            {
                o.OrderDate,
                o.Status,
                TotalAmount = string.Format(culture, "{0:C}", o.TotalAmount), 
                ProductList = o.OrderDetails.Any()
                    ? string.Join(", ", o.OrderDetails.Select(d => d.Products.Name)) 
                    : "Нет товаров"
            }).ToList();

            dGridOrders.ItemsSource = orderViewList;
        }
    }




    private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                UserWindow userWindow = new UserWindow();
                userWindow.Show();
                Window.GetWindow(this)?.Close();
            }
        }
    }
}
