using MauiApp4.Models;
using MauiApp4.Views;

namespace MauiApp4
{
    public partial class App : Application
    {
        public AppUser? CurrentUser { get; set; } = null;
        public App()
        {
            InitializeComponent();
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignInPage());
            return new Window(navPage);
        }
    }
}