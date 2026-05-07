using Shoes.Services;
using Shoes.ViewModels;

namespace Shoes.Views;

public partial class MainPage : ContentPage
{
    private MainViewModels viewModel;

    public MainPage()
    {
        InitializeComponent();

        viewModel = new MainViewModels();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.LoadProducts();
    }

    private async void OrdersButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new OrdersPage(SessionService.CurrentUser));
    }
}