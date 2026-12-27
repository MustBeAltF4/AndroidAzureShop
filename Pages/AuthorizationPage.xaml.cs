using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzureShop.Entities;

namespace AzureShop.Pages
{
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var currentuser = App.Context.Users.AsNoTracking()
                    .Include("Roles")
                    .FirstOrDefault(p => p.Login == TBoxLogin.Text);

                if (currentuser != null)
                {
                    App.CurrentUser = currentuser;
                    NavigationService.Navigate(new UserProductPage(currentuser));
                }
                else
                {
                    MessageBox.Show("Неверный логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Ошибка загрузки данных");
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
