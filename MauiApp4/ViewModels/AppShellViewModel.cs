using CommunityToolkit.Mvvm.ComponentModel;
using MauiApp4.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp4.ViewModels
{
    public class AppShellViewModel : ObservableObject
    {

        [ObservableProperty] private string _homeIcon;
        [ObservableProperty] private string _accountIcon;
        [ObservableProperty] private string _adminIcon;
        [ObservableProperty] private string _exitIcon;


        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }
        public ICommand LogoutCommand { get; }

        public ICommand NavigateToAccountPageCommand { get; }
        public ICommand NavigateToAdminPageCommand { get; }
        public ICommand NavigateToHomePageCommand { get; }


        public AppShellViewModel()
        {

            HomeIcon = Helpers.FontHelper.HOME_ICON;
            AccountIcon = Helpers.FontHelper.ACCOUNT_ICON;
            AdminIcon = Helpers.FontHelper.ADMIN_ICON;
            ExitIcon = Helpers.FontHelper.LOGOUT_ICON;

            LogoutCommand = new Command(Logout);
            NavigateToAccountPageCommand =
                new Command(async () => { await Shell.Current.GoToAsync("AccountPage"); });
            NavigateToAccountPageCommand =
                new Command(async () => { await Shell.Current.GoToAsync("AdminPage"); });
            NavigateToAccountPageCommand =
                new Command(async () => { await Shell.Current.GoToAsync("MainPage"); });
        }
        private async void Logout(object obj)
        {
            (App.Current as App)!.CurrentUser = null;
            OnPropertyChanged(nameof(IsAdmin));
            Application.Current.Windows[0].Page = new NavigationPage(new SignInPage());
        }
    }
}