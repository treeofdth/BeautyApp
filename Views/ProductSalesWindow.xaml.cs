using BeautyApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BeautyApp.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductSalesWindow.xaml
    /// </summary>
    public partial class ProductSalesWindow : Window
    {
        private Product _product;
        private BeautySalonDbContext _context;
        public ProductSalesWindow(Product product, BeautySalonDbContext context)
        {
            InitializeComponent();
            _product = product;
            _context = context;
            Title = $"Продажи товара: {_product.Title}";
            RefreshSales();
        }

        private void RefreshSales()
        {
            DgSales.ItemsSource = _context.ProductSales
                .Where(s => s.ProductId == _product.Id)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        private void BtnAddSale_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            var sale = new ProductSale
            {
                ProductId = _product.Id,
                Quantity = qty,
                SaleDate = DpSaleDate.SelectedDate ?? DateTime.Now
            };

            _context.ProductSales.Add(sale);
            _context.SaveChanges();
            RefreshSales();
        }

        private void BtnDeleteSale_Click(object sender, RoutedEventArgs e)
        {
            if (DgSales.SelectedItem is ProductSale sale)
            {
                _context.ProductSales.Remove(sale);
                _context.SaveChanges();
                RefreshSales();
            }
        }
    }
}
