using BeautyApp.Models;
using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для BulkCostWindow.xaml
    /// </summary>
    public partial class BulkCostWindow : Window
    {
        private List<Product> _products;
        private BeautySalonDbContext _context;
        public BulkCostWindow(List<Product> products, BeautySalonDbContext context)
        {
            InitializeComponent();
            _products = products;
            _context = context;
            TxtDelta.Text = products.Average(p => p.Cost).ToString("F2");
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(TxtDelta.Text, out decimal delta))
            {
                MessageBox.Show("Введите корректное числовое значение.");
                return;
            }

            foreach (var item in _products)
            {
                item.Cost += delta;
                if (item.Cost < 0) item.Cost = 0;
            }

            _context.SaveChanges();
            DialogResult = true;
        }
    }
}
