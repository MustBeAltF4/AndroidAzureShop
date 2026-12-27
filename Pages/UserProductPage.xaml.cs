using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzureShop.Entities;
using System.Data.Entity;

namespace AzureShop.Pages
{
    public partial class UserProductPage : Page
    {
        private Users _currentUser;

        public Visibility ControlOrders
        {
            get
            {
                if (App.CurrentUser?.Roles != null &&
                    (App.CurrentUser.Roles.RoleName == "Менеджер" ||
                     App.CurrentUser.Roles.RoleName == "Администратор"))
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public UserProductPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            this.DataContext = _currentUser;
            BtnOrders.Visibility = ControlOrders;

            ComboCategory.SelectedIndex = 0;
            ComboSortBy.SelectedIndex = 0;
            Loaded += (sender, e) => UpdateProduct();
        }

        private void ComboSortBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void ComboCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProduct();
        }

        private void UpdateProduct()
        {
            if (!IsLoaded || LvItems == null || ComboSortBy == null || ComboCategory == null || TBoxSearch == null) return;

            try
            {
                var prod = App.Context.View_1.AsNoTracking().ToList();

                // Сортировка
                if (ComboSortBy.SelectedIndex == 0)
                    prod = prod.OrderBy(p => p.FinalPrice).ToList();
                else
                    prod = prod.OrderByDescending(p => p.FinalPrice).ToList();

                // Фильтр по категории
                if (ComboCategory.SelectedIndex == 1)
                    prod = prod.Where(p => p.CategoryName == "Смартфоны").ToList();
                else if (ComboCategory.SelectedIndex == 2)
                    prod = prod.Where(p => p.CategoryName == "Планшеты").ToList();
                else if (ComboCategory.SelectedIndex == 3)
                    prod = prod.Where(p => p.CategoryName == "Аксессуары").ToList();

                // Поиск
                if (!string.IsNullOrWhiteSpace(TBoxSearch.Text))
                {
                    string search = TBoxSearch.Text.ToLower();
                    prod = prod.Where(p => p.ProductName.ToLower().Contains(search) ||
                                           p.ManufacturerName.ToLower().Contains(search)).ToList();
                }

                LvItems.ItemsSource = prod;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Ошибка загрузки данных");
            }
        }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из аккаунта?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                NavigationService.Navigate(new ProductPage());
            }
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int productId)
            {
                try
                {
                    var product = App.Context.Products.AsNoTracking()
                        .Include(p => p.ProductStock)
                        .Include(p => p.Manufacturers)
                        .FirstOrDefault(p => p.ProductID == productId);

                    if (product != null && product.ProductStock.Any(s => s.Quantity > 0 && s.Price.HasValue))
                    {
                        NavigationService.Navigate(new CreateOrderPage(product));
                    }
                    else
                    {
                        MessageBox.Show("Товар недоступен для заказа.");
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.GetBaseException().Message, "Ошибка загрузки данных");
                }
            }
        }
    }
}
