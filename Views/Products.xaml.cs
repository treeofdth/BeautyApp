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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BeautyApp.Views
{
    /// <summary>
    /// Логика взаимодействия для Products.xaml
    /// </summary>
    public partial class Products : Page
    {
        private BeautySalonDbContext _context = new BeautySalonDbContext();
        private List<Product> _filteredProducts = new List<Product>();
        private int _currentPage = 1;
        private const int PageSize = 15;
        public Products()
        {
            InitializeComponent();
            LoadManufacturers();
            UpdateData();
        }

        private void LoadManufacturers()
        {
            var list = _context.Manufacturers.ToList();
            list.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
            CmbManufacturer.ItemsSource = list;
            CmbManufacturer.SelectedIndex = 0;
        }

        private void UpdateData()
        {
            if (_context == null || TxtCount == null || DgProducts == null) return;

            var allProducts = _context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.ProductSales)
                .Include(p => p.AttachedProducts)
                .Include(p => p.MainProducts)
                .ToList();

            int totalCount = allProducts.Count;

            string search = TxtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                allProducts = allProducts.Where(p =>
                    p.Title.ToLower().Contains(search) ||
                    (p.Description != null && p.Description.ToLower().Contains(search))).ToList();
            }

            if (CmbManufacturer.SelectedItem is Manufacturer selectedMan && selectedMan.Id != 0)
            {
                allProducts = allProducts.Where(p => p.ManufacturerId == selectedMan.Id).ToList();
            }

            switch (CmbSort.SelectedIndex)
            {
                case 1:
                    allProducts = allProducts.OrderBy(p => p.Cost).ToList();
                    break;
                case 2:
                    allProducts = allProducts.OrderByDescending(p => p.Cost).ToList();
                    break;
            }

            _filteredProducts = allProducts;
            TxtCount.Text = $"Показано: {_filteredProducts.Count} из {totalCount}";

            _currentPage = 1;
            RenderPage();
        }

        private void RenderPage()
        {
            int maxPages = (int)Math.Ceiling((double)_filteredProducts.Count / PageSize);
            if (maxPages == 0) maxPages = 1;

            DgProducts.ItemsSource = _filteredProducts
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            TxtPageInfo.Text = $"Стр. {_currentPage} из {maxPages}";
        }

        private void FilterChanged(object sender, EventArgs e) => UpdateData();

        private void DgProducts_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Product product)
                e.Row.Background = product.CardBackground;
        }

        private void BtnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1) { _currentPage--; RenderPage(); }
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            int maxPages = (int)Math.Ceiling((double)_filteredProducts.Count / PageSize);
            if (_currentPage < maxPages) { _currentPage++; RenderPage(); }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductEditWindow(null, _context);
            if (win.ShowDialog() == true) UpdateData();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgProducts.SelectedItem is Product selected)
            {
                var win = new ProductEditWindow(selected, _context);
                if (win.ShowDialog() == true) UpdateData();
            }
            else MessageBox.Show("Выберите товар для редактирования.");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(DgProducts.SelectedItem is Product selected)) return;

            if (selected.ProductSales.Any())
            {
                MessageBox.Show("Нельзя удалить товар, так как по нему есть история продаж!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить товар «{selected.Title}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                selected.AttachedProducts.Clear();
                selected.MainProducts.Clear();

                _context.Products.Remove(selected);
                _context.SaveChanges();
                UpdateData();
            }
        }

        private void BtnBulkCost_Click(object sender, RoutedEventArgs e)
        {
            var selectedProducts = DgProducts.SelectedItems.Cast<Product>().ToList();
            if (selectedProducts.Count == 0)
            {
                MessageBox.Show("Выделите хотя бы один товар (удерживайте Ctrl или Shift).");
                return;
            }

            var win = new BulkCostWindow(selectedProducts, _context);
            if (win.ShowDialog() == true) UpdateData();
        }

        private void BtnAttached_Click(object sender, RoutedEventArgs e)
        {
            if (DgProducts.SelectedItem is Product selected)
                new AttachedProductsWindow(selected, _context).ShowDialog();
        }

        private void BtnSales_Click(object sender, RoutedEventArgs e)
        {
            if (DgProducts.SelectedItem is Product selected)
                new ProductSalesWindow(selected, _context).ShowDialog();
        }
    }
}
