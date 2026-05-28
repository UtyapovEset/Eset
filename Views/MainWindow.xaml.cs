using Microsoft.EntityFrameworkCore;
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
using ToyStore.Data;
using ToyStore.Models;
using ToyStore.Views;

namespace ToyStore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _userRole;
        private string _userFullName;
        private string _currentView;

        public MainWindow(string userRole, string userFullName)
        {
            InitializeComponent();
            _userRole = userRole;
            _userFullName = userFullName;
            UserInfoText.Text = $"{_userFullName} ({_userRole})";

            SetupAccess();
            LoadProducts();
        }

        private void SetupAccess()
        {
            AddButton.Visibility = Visibility.Collapsed;
            EditButton.Visibility = Visibility.Collapsed;
            DeleteButton.Visibility = Visibility.Collapsed;
            FilterPanel.Visibility = Visibility.Collapsed;
            OrdersButton.Visibility = Visibility.Collapsed;

            if (_userRole == "Администратор")
            {
                AddButton.Visibility = Visibility.Visible;
                EditButton.Visibility = Visibility.Visible;
                DeleteButton.Visibility = Visibility.Visible;
                FilterPanel.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
            }
            else if (_userRole == "Менеджер")
            {
                FilterPanel.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
            }
        }

        private void LoadProducts()
        {
            _currentView = "Products";
            ImageBorder.Visibility = Visibility.Collapsed;

            using (var context = new AppDbContext())
            {
                var products = context.Products
                    .Include(p => p.Supplier)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Category)
                    .Select(p => new
                    {
                        p.Article,
                        p.Name,
                        p.Unit,
                        p.Price,
                        Поставщик = p.Supplier.Name,
                        Производитель = p.Manufacturer.Name,
                        Категория = p.Category.Name,
                        Скидка = p.Discount,
                        НаСкладе = p.StockQuantity,
                        p.Description,
                        p.Photo
                    })
                    .ToList();
                MainDataGrid.ItemsSource = products;
                StatusText.Text = $"Товаров: {products.Count}";
            }

            if (_userRole == "Администратор" || _userRole == "Менеджер")
            {
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            using (var context = new AppDbContext())
            {
                var categories = context.Categories.Select(c => c.Name).ToList();
                CategoryFilterCombo.ItemsSource = categories;
            }
        }

        private void LoadOrders()
        {
            _currentView = "Orders";
            ImageBorder.Visibility = Visibility.Collapsed;

            using (var context = new AppDbContext())
            {
                var orders = context.Orders
                    .Include(o => o.Client)
                    .Include(o => o.PickupPoint)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ToList()
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderNumber,
                        o.OrderDate,
                        o.DeliveryDate,
                        ПунктВыдачи = o.PickupPoint.Address,
                        Клиент = o.Client.FullName,
                        o.PickupCode,
                        o.Status,
                        Товары = string.Join(", ", o.OrderItems.Select(oi => $"{oi.Product.Name} x{oi.Quantity}"))
                    })
                    .ToList();
                MainDataGrid.ItemsSource = orders;
                StatusText.Text = $"Заказов: {orders.Count}";
            }
        }

        private void MainDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (_currentView == "Products" && MainDataGrid.SelectedItem != null)
            {
                dynamic selected = MainDataGrid.SelectedItem;
                string photoName = selected.Photo;

                if (!string.IsNullOrEmpty(photoName))
                {
                    try
                    {
                        string imagePath = $"/Images/{photoName}";
                        ProductImage.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
                        ProductNameText.Text = selected.Name;
                        ProductPriceText.Text = $"Цена: {selected.Price} руб.";
                        ProductStockText.Text = $"В наличии: {selected.НаСкладе} шт.";
                        ImageBorder.Visibility = Visibility.Visible;
                    }
                    catch
                    {
                        ImageBorder.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    ImageBorder.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentView == "Products")
            {
                var product = new Product { Discount = 0, StockQuantity = 0 };
                var editWindow = new ProductEditWindow(product, true);
                if (editWindow.ShowDialog() == true)
                {
                    using (var context = new AppDbContext())
                    {
                        context.Products.Add(editWindow.Product);
                        context.SaveChanges();
                    }
                    LoadProducts();
                }
            }
            else if (_currentView == "Orders")
            {
                var order = new Order { OrderDate = DateTime.Now, Status = "Новый" };
                var editWindow = new OrderEditWindow(order, true);
                if (editWindow.ShowDialog() == true)
                {
                    using (var context = new AppDbContext())
                    {
                        context.Orders.Add(editWindow.Order);
                        context.SaveChanges();
                    }
                    LoadOrders();
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_currentView == "Products")
            {
                dynamic selected = MainDataGrid.SelectedItem;
                string article = selected.Article;

                using (var context = new AppDbContext())
                {
                    var product = context.Products.Find(article);
                    if (product != null)
                    {
                        var editWindow = new ProductEditWindow(product, false);
                        if (editWindow.ShowDialog() == true)
                        {
                            context.Products.Update(editWindow.Product);
                            context.SaveChanges();
                            LoadProducts();
                        }
                    }
                }
            }
            else if (_currentView == "Orders")
            {
                dynamic selected = MainDataGrid.SelectedItem;
                int orderId = selected.Id;

                using (var context = new AppDbContext())
                {
                    var order = context.Orders
                        .Include(o => o.OrderItems)
                        .FirstOrDefault(o => o.Id == orderId);

                    if (order != null)
                    {
                        var editWindow = new OrderEditWindow(order, false);
                        if (editWindow.ShowDialog() == true)
                        {
                            context.Orders.Update(editWindow.Order);
                            context.SaveChanges();
                            LoadOrders();
                        }
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_currentView == "Products")
                {
                    dynamic selected = MainDataGrid.SelectedItem;
                    string article = selected.Article;

                    using (var context = new AppDbContext())
                    {
                        var product = context.Products.Find(article);
                        if (product != null)
                        {
                            context.Products.Remove(product);
                            context.SaveChanges();
                            LoadProducts();
                        }
                    }
                }
                else if (_currentView == "Orders")
                {
                    dynamic selected = MainDataGrid.SelectedItem;
                    int orderId = selected.Id;

                    using (var context = new AppDbContext())
                    {
                        var order = context.Orders
                            .Include(o => o.OrderItems)
                            .FirstOrDefault(o => o.Id == orderId);

                        if (order != null)
                        {
                            context.OrderItems.RemoveRange(order.OrderItems);
                            context.Orders.Remove(order);
                            context.SaveChanges();
                            LoadOrders();
                        }
                    }
                }
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            CategoryFilterCombo.SelectedIndex = -1;
            SortComboBox.SelectedIndex = -1;
            SearchTextBox.Text = "";
            if (_currentView == "Products") LoadProducts();
            else LoadOrders();
        }

        private void ApplyFilter()
        {
            if (_currentView == "Products")
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Products
                        .Include(p => p.Supplier)
                        .Include(p => p.Manufacturer)
                        .Include(p => p.Category)
                        .AsQueryable();

                    if (CategoryFilterCombo.SelectedItem != null)
                    {
                        string category = CategoryFilterCombo.SelectedItem.ToString();
                        query = query.Where(p => p.Category.Name == category);
                    }

                    if (!string.IsNullOrEmpty(SearchTextBox.Text))
                    {
                        string search = SearchTextBox.Text.ToLower();
                        query = query.Where(p => p.Name.ToLower().Contains(search));
                    }

                    if (SortComboBox.SelectedIndex == 0)
                        query = query.OrderBy(p => p.Name);
                    else if (SortComboBox.SelectedIndex == 1)
                        query = query.OrderByDescending(p => p.Name);
                    else if (SortComboBox.SelectedIndex == 2)
                        query = query.OrderBy(p => p.Price);
                    else if (SortComboBox.SelectedIndex == 3)
                        query = query.OrderByDescending(p => p.Price);

                    var products = query.Select(p => new
                    {
                        p.Article,
                        p.Name,
                        p.Unit,
                        p.Price,
                        Поставщик = p.Supplier.Name,
                        Производитель = p.Manufacturer.Name,
                        Категория = p.Category.Name,
                        Скидка = p.Discount,
                        НаСкладе = p.StockQuantity,
                        p.Description,
                        p.Photo
                    }).ToList();

                    MainDataGrid.ItemsSource = products;
                    StatusText.Text = $"Найдено товаров: {products.Count}";
                }
            }
        }
    }
}