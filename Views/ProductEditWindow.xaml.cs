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
using ToyStore.Data;
using ToyStore.Models;

namespace ToyStore.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        public Product Product { get; private set; }

        public ProductEditWindow(Product product, bool isNew)
        {
            InitializeComponent();
            Product = product;

            LoadComboBoxes();

            if (!isNew)
            {
                ArticleTextBox.Text = product.Article;
                ArticleTextBox.IsEnabled = false;
                NameTextBox.Text = product.Name;
                UnitTextBox.Text = product.Unit;
                PriceTextBox.Text = product.Price.ToString();
                SupplierCombo.SelectedValue = product.SupplierId;
                ManufacturerCombo.SelectedValue = product.ManufacturerId;
                CategoryCombo.SelectedValue = product.CategoryId;
                DiscountTextBox.Text = product.Discount.ToString();
                StockTextBox.Text = product.StockQuantity.ToString();
                DescriptionTextBox.Text = product.Description;
                PhotoTextBox.Text = product.Photo;
            }
            else
            {
                UnitTextBox.Text = "шт.";
                DiscountTextBox.Text = "0";
                StockTextBox.Text = "0";
            }
        }

        private void LoadComboBoxes()
        {
            using (var context = new AppDbContext())
            {
                var suppliers = context.Suppliers.ToList();
                SupplierCombo.ItemsSource = suppliers;
                SupplierCombo.DisplayMemberPath = "Name";
                SupplierCombo.SelectedValuePath = "Id";

                var manufacturers = context.Manufacturers.ToList();
                ManufacturerCombo.ItemsSource = manufacturers;
                ManufacturerCombo.DisplayMemberPath = "Name";
                ManufacturerCombo.SelectedValuePath = "Id";

                var categories = context.Categories.ToList();
                CategoryCombo.ItemsSource = categories;
                CategoryCombo.DisplayMemberPath = "Name";
                CategoryCombo.SelectedValuePath = "Id";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ArticleTextBox.Text) ||
                string.IsNullOrEmpty(NameTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Артикул и Наименование)",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SupplierCombo.SelectedValue == null ||
                ManufacturerCombo.SelectedValue == null ||
                CategoryCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика, производителя и категорию",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Product.Article = ArticleTextBox.Text;
            Product.Name = NameTextBox.Text;
            Product.Unit = UnitTextBox.Text;

            decimal price;
            if (decimal.TryParse(PriceTextBox.Text, out price))
                Product.Price = price;
            else
                Product.Price = 0;

            Product.SupplierId = (int)SupplierCombo.SelectedValue;
            Product.ManufacturerId = (int)ManufacturerCombo.SelectedValue;
            Product.CategoryId = (int)CategoryCombo.SelectedValue;

            int discount;
            if (int.TryParse(DiscountTextBox.Text, out discount))
                Product.Discount = discount;
            else
                Product.Discount = 0;

            int stock;
            if (int.TryParse(StockTextBox.Text, out stock))
                Product.StockQuantity = stock;
            else
                Product.StockQuantity = 0;

            Product.Description = DescriptionTextBox.Text;
            Product.Photo = PhotoTextBox.Text;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}