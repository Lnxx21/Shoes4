using Shoes.Models;
using Shoes.Services;
using System.Collections.ObjectModel;

namespace Shoes.ViewModels;

[QueryProperty(nameof(EditProduct), "Product")]
public class ProductEditViewModel : BaseViewModels
{
    private readonly DbService dbService = new DbService();

    private FileResult? selectedImage;
    private Supplier? selectedSupplier;
    private Manufacturer? selectedManufacturer;
    private ProductCategory? selectedCategory;
    private Product? editProduct;

    public Product Product { get; set; }

    public ObservableCollection<Supplier> Suppliers { get; set; } = new ObservableCollection<Supplier>();

    public ObservableCollection<Manufacturer> Manufacturers { get; set; } = new ObservableCollection<Manufacturer>();

    public ObservableCollection<ProductCategory> Categories { get; set; } = new ObservableCollection<ProductCategory>();

    public Command SaveCommand { get; }

    public Command DeleteCommand { get; }

    public Command SelectImageCommand { get; }

    public bool IsEdit
    {
        get
        {
            return Product.IdProduct != 0;
        }
    }

    public string PageTitle
    {
        get
        {
            if (IsEdit)
            {
                return "Редактирование товара";
            }

            return "Добавление товара";
        }
    }

    public string ImagePreview
    {
        get
        {
            if (selectedImage != null)
            {
                return selectedImage.FullPath;
            }

            if (!string.IsNullOrWhiteSpace(Product.Photo))
            {
                return Product.Photo;
            }

            return "picture.png";
        }
    }

    public Product? EditProduct
    {
        get
        {
            return editProduct;
        }
        set
        {
            editProduct = value;

            if (editProduct != null)
            {
                Product = editProduct;

                OnPropertyChanged(nameof(Product));
                OnPropertyChanged(nameof(IsEdit));
                OnPropertyChanged(nameof(PageTitle));
                OnPropertyChanged(nameof(ImagePreview));

                SetSelectedValues();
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
        }
    }

    public Manufacturer? SelectedManufacturer
    {
        get
        {
            return selectedManufacturer;
        }
        set
        {
            selectedManufacturer = value;
            OnPropertyChanged();
        }
    }

    public ProductCategory? SelectedCategory
    {
        get
        {
            return selectedCategory;
        }
        set
        {
            selectedCategory = value;
            OnPropertyChanged();
        }
    }

    public ProductEditViewModel()
    {
        Product = new Product
        {
            Article = "",
            NameProduct = "",
            UnitMeasurement = "шт.",
            Price = 0,
            Discount = 0,
            QuantityStock = 0,
            Description = "",
            Photo = "picture.png"
        };

        SaveCommand = new Command(SaveProduct);
        DeleteCommand = new Command(DeleteProduct);
        SelectImageCommand = new Command(SelectImage);

        LoadData();
    }

    private async void LoadData()
    {
        ObservableCollection<Supplier> suppliers = await dbService.GetSuppliersAsync();
        ObservableCollection<Manufacturer> manufacturers = await dbService.GetManufacturersAsync();
        ObservableCollection<ProductCategory> categories = await dbService.GetCategoriesAsync();

        Suppliers.Clear();
        Manufacturers.Clear();
        Categories.Clear();

        foreach (Supplier supplier in suppliers)
        {
            Suppliers.Add(supplier);
        }

        foreach (Manufacturer manufacturer in manufacturers)
        {
            Manufacturers.Add(manufacturer);
        }

        foreach (ProductCategory category in categories)
        {
            Categories.Add(category);
        }

        SetSelectedValues();
    }

    private void SetSelectedValues()
    {
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.IdSupplier == Product.SupplierFk);
        SelectedManufacturer = Manufacturers.FirstOrDefault(m => m.IdManufacturer == Product.ManufacturerFk);
        SelectedCategory = Categories.FirstOrDefault(c => c.IdProductCategory == Product.ProductCategoryFk);

        if (SelectedSupplier == null)
        {
            SelectedSupplier = Suppliers.FirstOrDefault();
        }

        if (SelectedManufacturer == null)
        {
            SelectedManufacturer = Manufacturers.FirstOrDefault();
        }

        if (SelectedCategory == null)
        {
            SelectedCategory = Categories.FirstOrDefault();
        }
    }

    private async void SelectImage()
    {
        try
        {
            selectedImage = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите изображение товара",
                FileTypes = FilePickerFileType.Images
            });

            OnPropertyChanged(nameof(ImagePreview));
        }
        catch
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка",
                "Не удалось выбрать изображение.",
                "OK");
        }
    }

    private async void SaveProduct()
    {
        if (string.IsNullOrWhiteSpace(Product.Article))
        {
            await ShowError("Введите артикул товара.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Product.NameProduct))
        {
            await ShowError("Введите наименование товара.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Product.Description))
        {
            await ShowError("Введите описание товара.");
            return;
        }

        if (Product.Price < 0)
        {
            await ShowError("Цена товара не может быть отрицательной.");
            return;
        }

        if (Product.QuantityStock < 0)
        {
            await ShowError("Количество на складе не может быть отрицательным.");
            return;
        }

        if (Product.Discount < 0)
        {
            await ShowError("Скидка не может быть отрицательной.");
            return;
        }

        if (SelectedSupplier == null)
        {
            await ShowError("Выберите поставщика.");
            return;
        }

        if (SelectedManufacturer == null)
        {
            await ShowError("Выберите производителя.");
            return;
        }

        if (SelectedCategory == null)
        {
            await ShowError("Выберите категорию товара.");
            return;
        }

        Product.SupplierFk = SelectedSupplier.IdSupplier;
        Product.ManufacturerFk = SelectedManufacturer.IdManufacturer;
        Product.ProductCategoryFk = SelectedCategory.IdProductCategory;

        try
        {
            if (IsEdit)
            {
                await dbService.EditProductAsync(Product, selectedImage);

                await Application.Current.MainPage.DisplayAlert(
                    "Информация",
                    "Товар успешно изменён.",
                    "OK");
            }
            else
            {
                await dbService.AddProductAsync(Product, selectedImage);

                await Application.Current.MainPage.DisplayAlert(
                    "Информация",
                    "Товар успешно добавлен.",
                    "OK");
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка",
                "Не удалось сохранить товар.\n\n" + ex.Message,
                "OK");
        }
    }

    private async void DeleteProduct()
    {
        bool result = await Application.Current.MainPage.DisplayAlert(
            "Предупреждение",
            "Вы действительно хотите удалить товар? Это действие нельзя будет отменить.",
            "Удалить",
            "Отмена");

        if (!result)
        {
            return;
        }

        try
        {
            await dbService.DeleteProductAsync(Product.IdProduct);

            await Application.Current.MainPage.DisplayAlert(
                "Информация",
                "Товар успешно удалён.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка удаления",
                "Не удалось удалить товар. Возможно, товар присутствует в заказе.\n\n" + ex.Message,
                "OK");
        }
    }

    private async Task ShowError(string message)
    {
        await Application.Current.MainPage.DisplayAlert(
            "Ошибка ввода",
            message + "\nИсправьте данные и повторите попытку.",
            "OK");
    }
}