using Shoes.Views;

namespace Shoes;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute("ProductEditPage", typeof(ProductEditPage));
    }
}