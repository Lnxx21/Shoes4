using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Shoes.Models;
using Shoes.Services;

namespace Shoes.ViewModels;

public class OrderEditViewModel : INotifyPropertyChanged
{
    private readonly DbService dbService = new DbService();

    private User? currentUser;
    private Order order;

    public ObservableCollection<PickUpPoint> PickUpPoints { get; set; } = new ObservableCollection<PickUpPoint>();
    public ObservableCollection<string> OrderStatuses { get; set; } = new ObservableCollection<string>();

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public bool IsEditMode { get; set; }

    public string TitleText
    {
        get
        {
            if (IsEditMode)
            {
                return "Редактирование заказа";
            }

            return "Добавление заказа";
        }
    }

    public string? Article
    {
        get
        {
            return order.Article;
        }
        set
        {
            order.Article = value;
            OnPropertyChanged();
        }
    }

    public string OrderStatus
    {
        get
        {
            return order.OrderStatus;
        }
        set
        {
            order.OrderStatus = value;
            OnPropertyChanged();
        }
    }

    private PickUpPoint? selectedPickUpPoint;

    public PickUpPoint? SelectedPickUpPoint
    {
        get
        {
            return selectedPickUpPoint;
        }
        set
        {
            selectedPickUpPoint = value;
            OnPropertyChanged();
        }
    }

    public DateTime DateOrder
    {
        get
        {
            return order.DateOrder.ToDateTime(TimeOnly.MinValue);
        }
        set
        {
            order.DateOrder = DateOnly.FromDateTime(value);
            OnPropertyChanged();
        }
    }

    public DateTime DateDelivery
    {
        get
        {
            return order.DateDelivery.ToDateTime(TimeOnly.MinValue);
        }
        set
        {
            order.DateDelivery = DateOnly.FromDateTime(value);
            OnPropertyChanged();
        }
    }

    public bool IsDeleteVisible
    {
        get
        {
            return IsEditMode;
        }
    }

    public OrderEditViewModel(User? user, Order? selectedOrder)
    {
        currentUser = user;

        if (selectedOrder == null)
        {
            IsEditMode = false;

            order = new Order
            {
                DateOrder = DateOnly.FromDateTime(DateTime.Now),
                DateDelivery = DateOnly.FromDateTime(DateTime.Now),
                OrderStatus = "Новый",
                ClientFk = user?.IdUsers ?? 0,
                ReceiptCode = 0
            };
        }
        else
        {
            IsEditMode = true;
            order = selectedOrder;
        }

        SaveCommand = new Command(async () => await SaveAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());

        OrderStatuses = dbService.GetOrderStatuses();

        _ = LoadPickUpPointsAsync();
    }

    private async Task LoadPickUpPointsAsync()
    {
        ObservableCollection<PickUpPoint> points = await dbService.GetPickUpPointsAsync();

        PickUpPoints.Clear();

        foreach (PickUpPoint point in points)
        {
            PickUpPoints.Add(point);

            if (point.IdPickUpPoints == order.PickUpPointFk)
            {
                SelectedPickUpPoint = point;
            }
        }

        OnPropertyChanged(nameof(SelectedPickUpPoint));
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Article))
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Введите артикул.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(OrderStatus))
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Выберите статус заказа.", "OK");
            return;
        }

        if (SelectedPickUpPoint == null)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Выберите пункт выдачи.", "OK");
            return;
        }

        if (DateDelivery < DateOrder)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", "Дата выдачи не может быть раньше даты заказа.", "OK");
            return;
        }

        order.PickUpPointFk = SelectedPickUpPoint.IdPickUpPoints;

        try
        {
            if (IsEditMode)
            {
                await dbService.EditOrderAsync(order);
            }
            else
            {
                await dbService.AddOrderAsync(order);
            }

            await Application.Current.MainPage.DisplayAlert("Успешно", "Данные заказа сохранены.", "OK");
            await Application.Current.MainPage.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async Task DeleteAsync()
    {
        bool result = await Application.Current.MainPage.DisplayAlert(
            "Удаление",
            "Удалить этот заказ?",
            "Да",
            "Нет");

        if (!result)
        {
            return;
        }

        try
        {
            await dbService.DeleteOrderAsync(order.IdOrder);

            await Application.Current.MainPage.DisplayAlert("Успешно", "Заказ удалён.", "OK");
            await Application.Current.MainPage.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}