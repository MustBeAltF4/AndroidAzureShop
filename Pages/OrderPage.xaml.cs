using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzureShop.Entities;

namespace AzureShop.Pages
{
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
        }

        private void Page_Load(object sender, RoutedEventArgs e)
        {
            UpdateOrder();
        }

        private void UpdateOrder()
        {
            try
            {
                LViewOrders.ItemsSource = App.Context.Orders.AsNoTracking()
                    .Include(o => o.Users)
                    .Include(o => o.OrderItems.Select(i => i.ProductStock.Products.Manufacturers))
                    .ToList();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public Visibility ControlOrdersActions
        {
            get
            {
                if (App.CurrentUser?.Roles != null &&
                    App.CurrentUser.Roles.RoleName == "Администратор")
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        private void LViewOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LViewOrders.SelectedItem is Orders selectedOrder)
            {
                LViewItems.ItemsSource = selectedOrder.OrderItems;
            }
            else
            {
                LViewItems.ItemsSource = null;
            }
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ADD_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Orders order)
            {
                try
                {
                    NavigationService.Navigate(new EditPageOrder(order));
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.GetBaseException().Message, "Ошибка загрузки данных");
                }
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            var currentOrder = (sender as Button)?.Tag as Orders;

            if (currentOrder != null &&
                MessageBox.Show($"Удалить заказ №{currentOrder.OrderID}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try { OrderService.Save(currentOrder, currentOrder.DataOrder, null); }
                catch (System.Exception ex) { MessageBox.Show(ex.Message, "Ошибка удаления"); }
                UpdateOrder();
            }
        }
    }
}
