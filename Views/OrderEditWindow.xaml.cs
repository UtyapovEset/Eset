using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        public Order Order { get; private set; }

        public OrderEditWindow(Order order, bool isNew)
        {
            InitializeComponent();
            Order = order;

            LoadComboBoxes();

            if (!isNew)
            {
                OrderNumberTextBox.Text = order.OrderNumber.ToString();
                OrderNumberTextBox.IsEnabled = false;
                ClientCombo.SelectedValue = order.ClientId;
                PickupPointCombo.SelectedValue = order.PickupPointId;
                OrderDatePicker.SelectedDate = order.OrderDate;
                DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                PickupCodeTextBox.Text = order.PickupCode.ToString();

                foreach (ComboBoxItem item in StatusComboBox.Items)
                {
                    if (item.Content.ToString() == order.Status)
                    {
                        StatusComboBox.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                OrderDatePicker.SelectedDate = DateTime.Now;
                DeliveryDatePicker.SelectedDate = DateTime.Now.AddDays(7);
                StatusComboBox.SelectedIndex = 0;
            }
        }

        private void LoadComboBoxes()
        {
            using (var context = new AppDbContext())
            {
                var clients = context.Users
                    .Include(u => u.Role)
                    .Where(u => u.Role.Name == "Авторизированный клиент")
                    .ToList();
                ClientCombo.ItemsSource = clients;
                ClientCombo.DisplayMemberPath = "FullName";
                ClientCombo.SelectedValuePath = "Id";

                var pickupPoints = context.PickupPoints.ToList();
                PickupPointCombo.ItemsSource = pickupPoints;
                PickupPointCombo.DisplayMemberPath = "Address";
                PickupPointCombo.SelectedValuePath = "Id";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OrderNumberTextBox.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ClientCombo.SelectedValue == null || PickupPointCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента и пункт выдачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int orderNumber;
            if (int.TryParse(OrderNumberTextBox.Text, out orderNumber))
                Order.OrderNumber = orderNumber;
            else
                Order.OrderNumber = 0;

            Order.ClientId = (int)ClientCombo.SelectedValue;
            Order.PickupPointId = (int)PickupPointCombo.SelectedValue;
            Order.OrderDate = OrderDatePicker.SelectedDate ?? DateTime.Now;
            Order.DeliveryDate = DeliveryDatePicker.SelectedDate ?? DateTime.Now;

            int pickupCode;
            if (int.TryParse(PickupCodeTextBox.Text, out pickupCode))
                Order.PickupCode = pickupCode;
            else
                Order.PickupCode = 0;

            Order.Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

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