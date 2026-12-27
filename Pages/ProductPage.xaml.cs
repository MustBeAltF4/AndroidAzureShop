using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AzureShop.Pages
{
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            try { LViewProduct.ItemsSource = App.Context.View_1.AsNoTracking().ToList(); }
            catch (System.Exception ex)
            {
                MessageBox.Show("Проверьте SQL Server, базу YP и App.config.\n" +
                    ex.GetBaseException().Message, "Каталог недоступен");
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы не авторизованы. Авторизоваться?",
                "Требуется вход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new AuthorizationPage());
            }
        }

        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}
