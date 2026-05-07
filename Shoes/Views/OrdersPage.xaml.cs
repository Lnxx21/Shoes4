using Shoes.Models;
using Shoes.ViewModels;

namespace Shoes.Views;

public partial class OrdersPage : ContentPage
{
    private OrdersViewModel viewModel;

    public OrdersPage(User? user)
    {
        InitializeComponent();

        viewModel = new OrdersViewModel(user);
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadOrdersAsync();
    }
}