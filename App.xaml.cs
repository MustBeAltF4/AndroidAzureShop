using System.Windows;

namespace AzureShop
{
    public partial class App : Application
    {
        public static Entities.YPEntities1 Context { get; } = new Entities.YPEntities1();
        public static Entities.Users CurrentUser;

        protected override void OnExit(ExitEventArgs e)
        {
            Context.Dispose();
            base.OnExit(e);
        }
    }
}
