using MauiApp4.ViewModels;
using MauiApp4.Views;

namespace MauiApp4
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellViewModel vm)
        {
            InitializeComponent();

            BindingContext= new AppShellViewModel();
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
        }
    }
}
