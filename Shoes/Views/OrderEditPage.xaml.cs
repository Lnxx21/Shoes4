using Shoes.Models;
using Shoes.ViewModels;

namespace Shoes.Views;

public partial class OrderEditPage : ContentPage
{
    public OrderEditPage(User? user, Order? order)
    {
        InitializeComponent();

        BindingContext = new OrderEditViewModel(user, order);
    }
}