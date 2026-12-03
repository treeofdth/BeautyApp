using BeautyApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private BeautySalonDbContext _context;
        private bool _isNew;
        public ProductEditWindow(Product product, BeautySalonDbContext context)
        {
            InitializeComponent();
            _context = context;
            CmbManufacturer.ItemsSource = _context.Manufacturers.ToList();

            if (product == null)
            {
                _product = new Product { IsActive = true };
                _isNew = true;
                Title = "Добавление товара";
            }
            else
            {
                _product = product;
                _isNew = false;
                Title = "Редактирование товара";
            }

            DataContext = _product;
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog() == true)
            {
                string folder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Товары салона красоты");
                Directory.CreateDirectory(folder);

                string fileName = System.IO.Path.GetFileName(dlg.FileName);
                string destPath = System.IO.Path.Combine(folder, fileName);
                File.Copy(dlg.FileName, destPath, true);

                _product.MainImagePath = $@"Товары салона красоты\{fileName}";
                ImgPreview.GetBindingExpression(System.Windows.Controls.Image.SourceProperty)?.UpdateTarget();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_product.Title) || _product.Cost < 0 || _product.Manufacturer == null)
            {
                MessageBox.Show("Проверьте корректность заполнения названия, цены (неотрицательной) и производителя.");
                return;
            }

            if (_isNew) _context.Products.Add(_product);
            _context.SaveChanges();
            DialogResult = true;
        }
    }
}
