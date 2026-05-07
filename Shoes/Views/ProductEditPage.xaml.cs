using Shoes.ViewModels;

namespace Shoes.Views;

public partial class ProductEditPage : ContentPage
{
    public ProductEditPage()
    {
        InitializeComponent();

        BindingContext = new ProductEditViewModel();
    }
}