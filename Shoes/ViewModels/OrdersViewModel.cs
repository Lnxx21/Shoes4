using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Shoes.Models;
using Shoes.Services;
using Shoes.Views;

namespace Shoes.ViewModels;

public class OrdersViewModel : INotifyPropertyChanged
{
    private readonly DbService dbService = new DbService();

    private User? currentUser;

    public ObservableCollection<Order> Orders { get; set; } = new ObservableCollection<Order>();

    public ICommand LoadOrdersCommand { get; }
    public ICommand AddOrderCommand { get; }
    public ICommand OpenOrderCommand { get; }

    public bool IsAdmin
    {
        get
        {
            if (currentUser == null)
            {
                return false;
            }

            return currentUser.EmployeeRole.ToLower().Contains("администратор") ||
                   currentUser.EmployeeRole.ToLower().Contains("admin");
        }
    }

    public OrdersViewModel(User? user)
    {
        currentUser = user;

        LoadOrdersCommand = new Command(async () => await LoadOrdersAsync());
        AddOrderCommand = new Command(async () => await AddOrderAsync());
        OpenOrderCommand = new Command<Order>(async (order) => await OpenOrderAsync(order));
    }

    public async Task LoadOrdersAsync()
    {
        ObservableCollection<Order> orders = await dbService.GetOrdersAsync();

        Orders.Clear();

        foreach (Order order in orders)
        {
            Orders.Add(order);
        }
    }

    private async Task AddOrderAsync()
    {
        if (!IsAdmin)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Добавлять заказы может только администратор.", "OK");
            return;
        }

        await Application.Current.MainPage.Navigation.PushAsync(new OrderEditPage(currentUser, null));
    }

    private async Task OpenOrderAsync(Order order)
    {
        if (order == null)
        {
            return;
        }

        if (!IsAdmin)
        {
            await Application.Current.MainPage.DisplayAlert("Информация", "Редактировать заказы может только администратор.", "OK");
            return;
        }

        await Application.Current.MainPage.Navigation.PushAsync(new OrderEditPage(currentUser, order));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}