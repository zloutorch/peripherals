using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace peripherals
{
    public static class Manager
    {
        public static Frame MainFrame { get; set; }
        public static Users CurrentUser { get; set; }

        // Корзина товаров
        public static List<Products> Cart { get; set; } = new List<Products>();

    }
    public partial class Categories
    {
        public override string ToString()
        {
            return Name;
        }
    }
    
        public static class CartManager
        {
            public static List<Products> CartItems { get; private set; } = new List<Products>();

            public static void AddToCart(Products product)
            {
                CartItems.Add(product);
            }

            public static void RemoveFromCart(Products product)
            {
                CartItems.Remove(product);
            }

            public static void ClearCart()
            {
                CartItems.Clear();
            }
        }
    public static class AuthManager
    {
        public static Users CurrentUser { get; set; }
    }
    public class OrderViewModel
    {
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string ProductList { get; set; }
    }



}


