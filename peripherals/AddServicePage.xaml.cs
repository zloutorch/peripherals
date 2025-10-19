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
using Microsoft.Office.Interop.Word;
using Microsoft.Win32;

namespace peripherals
{
    /// <summary>
    /// Логика взаимодействия для AddServicePage.xaml
    /// </summary>
    public partial class AddServicePage : System.Windows.Controls.Page

    {
        private Products _currentProduct;
        private Categories _categories;

        public AddServicePage(Products selectedProduct)
        {
            InitializeComponent();
            LoadCategories();

            if (selectedProduct != null)
            {
                _currentProduct = selectedProduct;
            }
            else
            {
                _currentProduct = new Products();
            }

            DataContext = _currentProduct;

        }
        public AddServicePage()
        {
            InitializeComponent();

            LoadCategories();

            SetPlaceholder(txtName);
            SetPlaceholder(txtDescription);
            SetPlaceholder(txtPrice);
            SetPlaceholder(txtStockQuantity);
            SetPlaceholder(textFotoPath);
        }

        
        private void SetPlaceholder(TextBox textBox)
        {
            textBox.Text = textBox.Tag.ToString();
            textBox.Foreground = Brushes.Gray;

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == textBox.Tag.ToString())
                {
                    textBox.Text = "";
                    textBox.Foreground = Brushes.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = textBox.Tag.ToString();
                    textBox.Foreground = Brushes.Gray;
                }
            };
        }

        private void LoadCategories()
        {
            using (var context = new Entities())
            {
                var categories = context.Categories.ToList(); 
                comboCategory.ItemsSource = categories;
                comboCategory.SelectedValuePath = "Id";
                comboCategory.DisplayMemberPath = "Name";
            }

            if (_currentProduct != null && _currentProduct.CategoryId > 0)
            {
                comboCategory.SelectedValue = _currentProduct.CategoryId;
            }
        }




        private void btnFotoPath_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Файлы изображений (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (dlg.ShowDialog() == true)
            {
                textFotoPath.Text = dlg.FileName;
                _currentProduct.Image = dlg.FileName;
            }
        }



        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            _currentProduct.Name = txtName.Text;
            _currentProduct.Description = txtDescription.Text;

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                errors.AppendLine("Цена должна быть больше 0.");
            else
                _currentProduct.Price = price;

            if (!int.TryParse(txtStockQuantity.Text, out int stockQuantity))
                errors.AppendLine("Некорректный остаток.");
            else
                _currentProduct.StockQuantity = stockQuantity;

            if (string.IsNullOrWhiteSpace(_currentProduct.Name))
                errors.AppendLine("Введите название.");
            if (string.IsNullOrWhiteSpace(_currentProduct.Description))
                errors.AppendLine("Введите описание.");
            if (comboCategory.SelectedItem == null)
                errors.AppendLine("Выберите категорию.");
            else
                _currentProduct.CategoryId = (int)comboCategory.SelectedValue;

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var context = Entities.GetContext();

            if (_currentProduct.Id == 0)
                context.Products.Add(_currentProduct);

            try
            {
                context.SaveChanges();
                MessageBox.Show("Товар сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }







        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
    }
}