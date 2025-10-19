using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace peripherals
{
    public partial class UserServicePage : Page
    {
        public UserServicePage()
        {
            InitializeComponent();
            LoadProducts();
            LoadCategories();
        }

        private void LoadProducts()
        {
            using (var context = new Entities()) // Создаём новый экземпляр контекста
            {
                dGridService.ItemsSource = context.Products
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Description,
                        p.Price,
                        CategoryName = p.Categories.Name, // Категория
                        p.StockQuantity,
                        p.Image
                    })
                    .ToList(); // Выполняем запрос сразу
            }
        }
        private void LoadCategories()
        {
            if (CmbCategoryFilter == null) return; // Проверяем, загружен ли ComboBox

            using (var context = new Entities()) // Создаем новый экземпляр контекста
            {
                var categories = context.Categories
                                        .Select(c => c.Name)
                                        .ToList(); // Загружаем категории из базы данных

                categories.Insert(0, "Все категории"); // Добавляем вариант "Все категории"

                CmbCategoryFilter.ItemsSource = categories;
                CmbCategoryFilter.SelectedIndex = 0; // Устанавливаем "Все категории" по умолчанию
            }
        }






        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                LoadProducts();
                ApplyFilters();
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var selectedItem = button.DataContext;
            if (selectedItem == null)
            {
                MessageBox.Show("Ошибка! Товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int productId = (int)selectedItem.GetType().GetProperty("Id")?.GetValue(selectedItem, null);

            using (var context = new Entities()) // Открываем новый контекст
            {
                var selectedProduct = context.Products.FirstOrDefault(p => p.Id == productId);
                if (selectedProduct == null)
                {
                    MessageBox.Show("Ошибка! Товар не найден в базе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CartManager.AddToCart(selectedProduct);
                MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

            private void TxtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TxtSearch.Text == "Введите название")
            {
                TxtSearch.Text = "";
                TxtSearch.Foreground = SystemColors.ControlTextBrush; // Универсальный цвет текста
            }
        }

        private void TxtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                TxtSearch.Text = "Введите название";
                TxtSearch.Foreground = SystemColors.ControlTextBrush; // Серый цвет для placeholder
            }
        }


        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbCategoryFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (CmbCategoryFilter == null) return; 

            using (var context = new Entities())
            {
                var filteredProducts = context.Products.AsQueryable();

                
                if (!string.IsNullOrWhiteSpace(TxtSearch.Text) && TxtSearch.Text != "Введите название")
                {
                    string searchText = TxtSearch.Text.ToLower();
                    filteredProducts = filteredProducts.Where(p => p.Name.ToLower().Contains(searchText));
                }

                
                if (CmbCategoryFilter.SelectedIndex > 0)
                {
                    string selectedCategory = CmbCategoryFilter.SelectedItem.ToString();
                    filteredProducts = filteredProducts.Where(p => p.Categories.Name == selectedCategory);
                }

                dGridService.ItemsSource = filteredProducts.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    CategoryName = p.Categories.Name,
                    p.StockQuantity,
                    p.Image
                }).ToList();
            }
        }



    }

}

