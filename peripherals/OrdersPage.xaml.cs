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
using System.IO;
using Microsoft.Office.Interop.Word;
using System.Reflection;
using System.Drawing;
using System.Xml.Linq;

namespace peripherals
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : System.Windows.Controls.Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var context = new Entities())
            {
                var orders = context.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => new
                    {
                        o.OrderDate,
                        o.Status,
                        o.TotalAmount,
                        UserName = o.Users.FullName,
                        ProductList = o.OrderDetails.Select(d => d.Products.Name).ToList()
                    })
                    .ToList() // Загружаем данные в память
                    .Select(o => new
                    {
                        o.OrderDate,
                        o.Status,
                        o.UserName, // Включаем имя пользователя
                        TotalAmount = $"{o.TotalAmount:N2} ₽", // Форматируем строку уже в памяти
                        ProductList = string.Join(", ", o.ProductList) // Собираем названия товаров
                    })
                    .ToList();
                dGridOrders.ItemsSource = orders;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack(); // Возвращаемся назад
        }

        private void BtnClearOrders_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить все заказы?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                using (var context = new Entities())
                {
                    // Удаляем связанные записи в OrderDetails
                    var orderDetails = context.OrderDetails.ToList();
                    context.OrderDetails.RemoveRange(orderDetails);
                    context.SaveChanges();  // Сохраняем удаление

                    // Удаляем связанные записи в Deliveries (если они есть)
                    var deliveries = context.Deliveries.ToList();
                    context.Deliveries.RemoveRange(deliveries);
                    context.SaveChanges();  // Сохраняем удаление

                    // Удаляем заказы
                    var orders = context.Orders.ToList();
                    context.Orders.RemoveRange(orders);
                    context.SaveChanges();  // Сохраняем удаление заказов
                }
                LoadOrders(); // Перезагружаем таблицу заказов
            }
        }

        private void BtnSaveToWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Создаем экземпляр приложения Word
                Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
                wordApp.Visible = false;

                // Создаем новый документ
                Document doc = wordApp.Documents.Add();

                // Добавляем заголовок
                Microsoft.Office.Interop.Word.Paragraph para = doc.Content.Paragraphs.Add();
                para.Range.Text = "Отчет по заказам пользователей";
                para.Range.Font.Bold = 1;
                para.Range.Font.Size = 16;
                para.Format.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                para.Range.InsertParagraphAfter();

                // Добавляем дату создания отчета
                para = doc.Content.Paragraphs.Add();
                para.Range.Text = $"Дата создания отчета: {DateTime.Now.ToShortDateString()}";
                para.Range.Font.Size = 12;
                para.Format.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
                para.Range.InsertParagraphAfter();

                // Добавляем таблицу
                // +1 для заголовков таблицы
                var dataItems = (dGridOrders.ItemsSource as System.Collections.IList);
                if (dataItems != null && dataItems.Count > 0)
                {
                    // Создаем таблицу (строки, столбцы)
                    Microsoft.Office.Interop.Word.Table table = doc.Tables.Add(para.Range, dataItems.Count + 1, 5);
                   

                    table.Borders.Enable = 1; // Включаем границы

                    // Добавляем заголовки
                    table.Cell(1, 1).Range.Text = "Пользователь";
                    table.Cell(1, 2).Range.Text = "Дата заказа";
                    table.Cell(1, 3).Range.Text = "Статус";
                    table.Cell(1, 4).Range.Text = "Сумма (₽)";
                    table.Cell(1, 5).Range.Text = "Товары";

                    // Форматируем заголовки
                    for (int i = 1; i <= 5; i++)
                    {
                        table.Cell(1, i).Range.Font.Bold = 1;
                        table.Cell(1, i).Shading.BackgroundPatternColor = WdColor.wdColorGray15;
                    }

                    // Заполняем данные
                    int row = 2; // Начинаем со второй строки (после заголовков)

                    // Используем рефлексию для получения данных из ItemsSource
                    foreach (var item in dataItems)
                    {
                        Type type = item.GetType();
                        PropertyInfo[] properties = type.GetProperties();

                        var userName = properties.First(p => p.Name == "UserName").GetValue(item, null)?.ToString() ?? "";
                        var orderDate = properties.First(p => p.Name == "OrderDate").GetValue(item, null)?.ToString() ?? "";
                        var status = properties.First(p => p.Name == "Status").GetValue(item, null)?.ToString() ?? "";
                        var totalAmount = properties.First(p => p.Name == "TotalAmount").GetValue(item, null)?.ToString() ?? "";
                        var productList = properties.First(p => p.Name == "ProductList").GetValue(item, null)?.ToString() ?? "";

                        table.Cell(row, 1).Range.Text = userName;
                        table.Cell(row, 2).Range.Text = orderDate;
                        table.Cell(row, 3).Range.Text = status;
                        table.Cell(row, 4).Range.Text = totalAmount;
                        table.Cell(row, 5).Range.Text = productList;

                        row++;
                    }

                    // Автоподбор ширины столбцов
                    table.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitContent);
                }
                else
                {
                    para = doc.Content.Paragraphs.Add();
                    para.Range.Text = "Нет данных для отображения";
                    para.Range.Font.Italic = 1;
                    para.Range.InsertParagraphAfter();
                }

                // Сохраняем документ (диалог выбора места сохранения)
                Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
                saveFileDialog.Filter = "Документ Word (*.docx)|*.docx";
                saveFileDialog.Title = "Сохранить отчет";
                saveFileDialog.FileName = "Отчет_по_заказам_" + DateTime.Now.ToString("dd_MM_yyyy");

                if (saveFileDialog.ShowDialog() == true)
                {
                    doc.SaveAs2(saveFileDialog.FileName);
                    MessageBox.Show("Отчет успешно сохранен", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Закрываем документ и приложение Word
                doc.Close();
                wordApp.Quit();

                // Освобождаем ресурсы
                System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}