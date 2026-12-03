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
    /// Логика взаимодействия для AttachedProductsWindow.xaml
    /// </summary>
    public partial class AttachedProductsWindow : Window
    {
        private Product _currentProduct;
        private BeautySalonDbContext _context;
        public AttachedProductsWindow(Product product, BeautySalonDbContext context)
        {
            InitializeComponent();
            _currentProduct = product;
            _context = context;
            Title = $"Рекомендуемые товары для: {_currentProduct.Title}";

            RefreshLists();
        }

        private void RefreshLists()
        {
            // Обновляем таблицу уже прикрепленных товаров
            DgAttached.ItemsSource = _currentProduct.AttachedProducts.ToList();

            // В выпадающий список загружаем все товары, кроме текущего и уже прикрепленных
            var attachedIds = _currentProduct.AttachedProducts.Select(p => p.Id).ToList();
            attachedIds.Add(_currentProduct.Id);

            CmbAllProducts.ItemsSource = _context.Products
                .Where(p => !attachedIds.Contains(p.Id))
                .OrderBy(p => p.Title)
                .ToList();

            if (CmbAllProducts.Items.Count > 0)
                CmbAllProducts.SelectedIndex = 0;
        }

        private void BtnAddAttached_Click(object sender, RoutedEventArgs e)
        {
            if (CmbAllProducts.SelectedItem is Product selectedToAdd)
            {
                _currentProduct.AttachedProducts.Add(selectedToAdd);
                _context.SaveChanges();
                RefreshLists();
            }
            else
            {
                MessageBox.Show("Выберите товар из списка для добавления.");
            }
        }

        private void BtnRemoveAttached_Click(object sender, RoutedEventArgs e)
        {
            if (DgAttached.SelectedItem is Product selectedToRemove)
            {
                _currentProduct.AttachedProducts.Remove(selectedToRemove);
                _context.SaveChanges();
                RefreshLists();
            }
            else
            {
                MessageBox.Show("Выберите товар в таблице для удаления из списка рекомендуемых.");
            }
        }
    }
}
