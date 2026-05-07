using System.Collections.ObjectModel;
using System.Net.Http.Json;
using Shoes.Models;
using System.Text;
using System.Text.Json;

namespace Shoes.Services;

public class DbService
{
    private readonly HttpClient httpClient = new HttpClient();

    private const string BaseUrl = "http://localhost:5238/api/";

    public async Task<ObservableCollection<Product>> GetProductAsync(
        string? searchTerm = null,
        bool isSortDescending = false,
        int? supplierId = null)
    {
        try
        {
            string url = BaseUrl + "DB";

            List<string> parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add($"searchTerm={Uri.EscapeDataString(searchTerm)}");
            }

            parameters.Add($"isSortDescending={isSortDescending}");

            if (supplierId != null && supplierId != 0)
            {
                parameters.Add($"supplierId={supplierId}");
            }

            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            HttpResponseMessage response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<Product>();
            }

            ObservableCollection<Product>? products =
                await response.Content.ReadFromJsonAsync<ObservableCollection<Product>>();

            return products ?? new ObservableCollection<Product>();
        }
        catch
        {
            return new ObservableCollection<Product>();
        }
    }

    public async Task<ObservableCollection<Supplier>> GetSuppliersAsync()
    {
        try
        {
            HttpResponseMessage response = await httpClient.GetAsync(BaseUrl + "DB/suppliers");

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<Supplier>();
            }

            ObservableCollection<Supplier>? suppliers =
                await response.Content.ReadFromJsonAsync<ObservableCollection<Supplier>>();

            return suppliers ?? new ObservableCollection<Supplier>();
        }
        catch
        {
            return new ObservableCollection<Supplier>();
        }
    }

    public async Task<ObservableCollection<Manufacturer>> GetManufacturersAsync()
    {
        try
        {
            HttpResponseMessage response = await httpClient.GetAsync(BaseUrl + "DB/manufacturers");

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<Manufacturer>();
            }

            ObservableCollection<Manufacturer>? manufacturers =
                await response.Content.ReadFromJsonAsync<ObservableCollection<Manufacturer>>();

            return manufacturers ?? new ObservableCollection<Manufacturer>();
        }
        catch
        {
            return new ObservableCollection<Manufacturer>();
        }
    }

    public async Task<ObservableCollection<ProductCategory>> GetCategoriesAsync()
    {
        try
        {
            HttpResponseMessage response = await httpClient.GetAsync(BaseUrl + "DB/categories");

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<ProductCategory>();
            }

            ObservableCollection<ProductCategory>? categories =
                await response.Content.ReadFromJsonAsync<ObservableCollection<ProductCategory>>();

            return categories ?? new ObservableCollection<ProductCategory>();
        }
        catch
        {
            return new ObservableCollection<ProductCategory>();
        }
    }

    public async Task AddProductAsync(Product product, FileResult? selectedImage)
    {
        MultipartFormDataContent form = await CreateProductFormAsync(product, selectedImage);

        HttpResponseMessage response = await httpClient.PostAsync(BaseUrl + "DB", form);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task EditProductAsync(Product product, FileResult? selectedImage)
    {
        MultipartFormDataContent form = await CreateProductFormAsync(product, selectedImage);

        HttpResponseMessage response = await httpClient.PutAsync(BaseUrl + "DB/" + product.IdProduct, form);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task DeleteProductAsync(int idProduct)
    {
        HttpResponseMessage response = await httpClient.DeleteAsync(BaseUrl + "DB/" + idProduct);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    private async Task<MultipartFormDataContent> CreateProductFormAsync(Product product, FileResult? selectedImage)
    {
        MultipartFormDataContent form = new MultipartFormDataContent();

        var productData = new
        {
            product.IdProduct,
            product.Article,
            product.NameProduct,
            product.UnitMeasurement,
            product.Price,
            product.SupplierFk,
            product.ManufacturerFk,
            product.ProductCategoryFk,
            product.Discount,
            product.QuantityStock,
            product.Description,
            Photo = ""
        };

        string productJson = JsonSerializer.Serialize(productData);

        form.Add(new StringContent(productJson, Encoding.UTF8, "application/json"), "productJson");

        if (selectedImage != null)
        {
            Stream stream = await selectedImage.OpenReadAsync();
            StreamContent imageContent = new StreamContent(stream);

            form.Add(imageContent, "image", selectedImage.FileName);
        }

        return form;
    }

    public async Task<User?> LoginAsync(string login, string password)
    {
        try
        {
            HttpResponseMessage response = await httpClient.PostAsJsonAsync(BaseUrl + "Auth/login", new
            {
                Login = login,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            User? user = await response.Content.ReadFromJsonAsync<User>();

            return user;
        }
        catch
        {
            return null;
        }
    }

    public async Task<ObservableCollection<Order>> GetOrdersAsync()
    {
        try
        {
            HttpResponseMessage response = await httpClient.GetAsync(BaseUrl + "DB/orders");

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<Order>();
            }

            ObservableCollection<Order>? orders =
                await response.Content.ReadFromJsonAsync<ObservableCollection<Order>>();

            return orders ?? new ObservableCollection<Order>();
        }
        catch
        {
            return new ObservableCollection<Order>();
        }
    }

    public async Task<ObservableCollection<PickUpPoint>> GetPickUpPointsAsync()
    {
        try
        {
            HttpResponseMessage response = await httpClient.GetAsync(BaseUrl + "DB/pickup-points");

            if (!response.IsSuccessStatusCode)
            {
                return new ObservableCollection<PickUpPoint>();
            }

            ObservableCollection<PickUpPoint>? pickUpPoints =
                await response.Content.ReadFromJsonAsync<ObservableCollection<PickUpPoint>>();

            return pickUpPoints ?? new ObservableCollection<PickUpPoint>();
        }
        catch
        {
            return new ObservableCollection<PickUpPoint>();
        }
    }

    public ObservableCollection<string> GetOrderStatuses()
    {
        return new ObservableCollection<string>
        {
            "Новый",
            "В обработке",
            "Готов к выдаче",
            "Выдан",
            "Отменен"
        };
    }

    public async Task AddOrderAsync(Order order)
    {
        HttpResponseMessage response = await httpClient.PostAsJsonAsync(BaseUrl + "DB/orders", order);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task EditOrderAsync(Order order)
    {
        HttpResponseMessage response = await httpClient.PutAsJsonAsync(BaseUrl + "DB/orders/" + order.IdOrder, order);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task DeleteOrderAsync(int idOrder)
    {
        HttpResponseMessage response = await httpClient.DeleteAsync(BaseUrl + "DB/orders/" + idOrder);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}