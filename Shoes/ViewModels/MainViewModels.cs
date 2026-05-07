using Shoes.Models;
using Shoes.Services;
using System.Collections.ObjectModel;

namespace Shoes.ViewModels;

public class MainViewModels : BaseViewModels
{
    private readonly DbService dbService = new DbService();

    private string searchStr = "";
    private bool isSortAscending = true;
    private bool isSortDescending = false;
    private Supplier? selectedSupplier;
    private Product? selectedProduct;

    public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

    public ObservableCollection<Supplier> Suppliers { get; set; } = new ObservableCollection<Supplier>();

    public Command LogoutCommand { get; }

    public Command AddProductCommand { get; }

    public string UserFullName
    {
        get
        {
            return SessionService.UserFullName;
        }
    }

    public bool IsManagerOrAdmin
    {
        get
        {
            return SessionService.CurrentUser != null &&
                   (SessionService.CurrentUser.EmployeeRole == "Менеджер" ||
                    SessionService.CurrentUser.EmployeeRole == "Администратор");
        }
    }

    public bool IsAdmin
    {
        get
        {
            return SessionService.CurrentUser != null &&
                   SessionService.CurrentUser.EmployeeRole == "Администратор";
        }
    }

    public string SearchStr
    {
        get
        {
            return searchStr;
        }
        set
        {
            searchStr = value;
            OnPropertyChanged();

            LoadProducts();
        }
    }

    public bool IsSortAscending
    {
        get
        {
            return isSortAscending;
        }
        set
        {
            isSortAscending = value;
            OnPropertyChanged();

            if (value)
            {
                isSortDescending = false;
                OnPropertyChanged(nameof(IsSortDescending));

                LoadProducts();
            }
        }
    }

    public bool IsSortDescending
    {
        get
        {
            return isSortDescending;
        }
        set
        {
            isSortDescending = value;
            OnPropertyChanged();

            if (value)
            {
                isSortAscending = false;
                OnPropertyChanged(nameof(IsSortAscending));

                LoadProducts();
            }
        }
    }

    public Supplier? SelectedSupplier
    {
        get
        {
            return selectedSupplier;
        }
        set
        {
            selectedSupplier = value;
            OnPropertyChanged();

            LoadProducts();
        }
    }

    public Product? SelectedProduct
    {
        get
        {
            return selectedProduct;
        }
        set
        {
            selectedProduct = value;
            OnPropertyChanged();

            if (selectedProduct != null && IsAdmin)
            {
                Product product = selectedProduct;

                selectedProduct = null;
                OnPropertyChanged(nameof(SelectedProduct));

                Shell.Current.GoToAsync("ProductEditPage", new Dictionary<string, object>
                {
                    ["Product"] = product
                });
            }
        }
    }

    public MainViewModels()
    {
        LogoutCommand = new Command(Logout);
        AddProductCommand = new Command(AddProduct);

        LoadSuppliers();
        LoadProducts();
    }

    public async void LoadProducts()
    {
        int? supplierId = null;

        if (SelectedSupplier != null && SelectedSupplier.IdSupplier != 0)
        {
            supplierId = SelectedSupplier.IdSupplier;
        }

        ObservableCollection<Product> products =
            await dbService.GetProductAsync(SearchStr, IsSortDescending, supplierId);

        Products.Clear();

        foreach (Product product in products)
        {
            Products.Add(product);
        }
    }

    private async void LoadSuppliers()
    {
        ObservableCollection<Supplier> suppliers = await dbService.GetSuppliersAsync();

        Suppliers.Clear();

        Suppliers.Add(new Supplier
        {
            IdSupplier = 0,
            Supplier1 = "Все поставщики"
        });

        foreach (Supplier supplier in suppliers)
        {
            Suppliers.Add(supplier);
        }

        SelectedSupplier = Suppliers.FirstOrDefault();
    }

    private async void AddProduct()
    {
        if (!IsAdmin)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка доступа",
                "Добавлять товары может только администратор.",
                "OK");

            return;
        }

        await Shell.Current.GoToAsync("ProductEditPage");
    }

    private async void Logout()
    {
        SessionService.CurrentUser = null;
        SessionService.IsGuest = false;

        await Shell.Current.GoToAsync("//LoginPage");
    }
}