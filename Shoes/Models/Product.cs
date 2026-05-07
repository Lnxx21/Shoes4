using System.Collections.Generic;

namespace Shoes.Models;

public partial class Product
{
    public int IdProduct { get; set; }

    public string Article { get; set; } = null!;

    public string NameProduct { get; set; } = null!;

    public string UnitMeasurement { get; set; } = null!;

    public decimal Price { get; set; }

    public int SupplierFk { get; set; }

    public int ManufacturerFk { get; set; }

    public int ProductCategoryFk { get; set; }

    public decimal Discount { get; set; }

    public int QuantityStock { get; set; }

    public string Description { get; set; } = null!;

    public virtual Supplier SupplierFkNavigation { get; set; } = null!;

    public virtual Manufacturer ManufacturerFkNavigation { get; set; } = null!;

    public virtual ProductCategory ProductCategoryFkNavigation { get; set; } = null!;

    public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();

    public string ManufacturerName { get; set; } = "";

    public string SupplierName { get; set; } = "";

    public string ProductCategory { get; set; } = "";

    public decimal FinalPrice
    {
        get
        {
            return Price - Price * Discount / 100;
        }
    }

    public bool HasDiscount
    {
        get
        {
            return Discount > 0;
        }
    }

    public bool IsHighDiscount
    {
        get
        {
            return Discount > 15;
        }
    }

    public bool IsOutOfStock
    {
        get
        {
            return QuantityStock == 0;
        }
    }

    private string? photo;

    public string Photo
    {
        set
        {
            photo = value;
        }
        get
        {
            if (string.IsNullOrWhiteSpace(photo))
            {
                return "picture.png";
            }

            return $"http://localhost:5238/images/{photo}";
        }
    }
}