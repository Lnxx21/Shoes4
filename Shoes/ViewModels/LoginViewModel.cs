using System.Windows.Input;
using Shoes.Models;
using Shoes.Services;
using Shoes.Views;

namespace Shoes.ViewModels;

public class LoginViewModel : BaseViewModels
{
    private readonly DbService dbService = new DbService();

    private string login = "";

    public string Login
    {
        get
        {
            return login;
        }
        set
        {
            login = value;
            OnPropertyChanged();
        }
    }

    private string password = "";

    public string Password
    {
        get
        {
            return password;
        }
        set
        {
            password = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoginCommand { get; }

    public ICommand GuestCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new Command(LoginUser);
        GuestCommand = new Command(LoginGuest);
    }

    private async void LoginUser()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка",
                "Введите логин и пароль",
                "OK");

            return;
        }

        User? user = await dbService.LoginAsync(Login, Password);

        if (user == null)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка",
                "Неверный логин или пароль",
                "OK");

            return;
        }

        SessionService.CurrentUser = user;
        SessionService.IsGuest = false;

        await Shell.Current.GoToAsync(nameof(MainPage));
    }

    private async void LoginGuest()
    {
        SessionService.CurrentUser = null;
        SessionService.IsGuest = true;

        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}