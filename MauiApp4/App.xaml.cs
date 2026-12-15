using MauiApp4.Models;

namespace MauiApp4
{
    public partial class App : Application
    {


        public AppUser? CurrentUser { get; set; } = null;

        public bool DebugMode { get; set; } = true; // Set to true for debugging purposes, false for production





        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //  return new Window(new AppShell());
            return new Window(new Views.SignUpView());
        }
    }
}