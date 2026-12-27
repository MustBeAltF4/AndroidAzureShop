using System.Windows;

namespace AzureShop
{
    public partial class MainWindow : Window
    {
        private bool _clearLoginHistory;

        public MainWindow()
        {
            InitializeComponent();
            FrameMain.Navigating += (sender, e) =>
            {
                if (e.NavigationMode == System.Windows.Navigation.NavigationMode.Forward)
                    e.Cancel = true;
            };
            FrameMain.Navigated += (sender, e) =>
            {
                if (e.Content is Pages.ProductPage || (e.Content is Pages.UserProductPage &&
                    App.CurrentUser != null &&
                    _clearLoginHistory))
                {
                    while (FrameMain.CanGoBack) FrameMain.RemoveBackEntry();
                    _clearLoginHistory = false;
                }
                if (e.Content is Pages.AuthorizationPage) _clearLoginHistory = true;
            };
            FrameMain.Navigate(new Pages.ProductPage());
        }
    }
}
