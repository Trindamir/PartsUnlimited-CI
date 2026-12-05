using PartsUnlimited.Web.Models;

namespace PartsUnlimited.Web.Services;

public interface IProductCatalog
{
    IReadOnlyList<Product> GetAll();
    IReadOnlyList<Product> GetByCategory(string category);
    Product? FindById(int id);
    decimal CalculateTotal(IEnumerable<(int ProductId, int Quantity)> items);
}

/// <summary>Каталог товаров, хранящийся в памяти (для учебного примера).</summary>
public sealed class ProductCatalog : IProductCatalog
{
    private readonly List<Product> _products =
    [
        new(1, "Тормозные колодки", "Тормоза", 2490m, 12),
        new(2, "Тормозной диск", "Тормоза", 4590m, 5),
        new(3, "Масляный фильтр", "Масла и фильтры", 590m, 40),
        new(4, "Моторное масло 5W-30, 4 л", "Масла и фильтры", 3290m, 0),
        new(5, "Аккумулятор 60 А·ч", "Электрика", 7990m, 3),
        new(6, "Свеча зажигания", "Электрика", 450m, 100),
    ];

    public IReadOnlyList<Product> GetAll() => _products;

    public IReadOnlyList<Product> GetByCategory(string category) =>
        _products
            .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public Product? FindById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public decimal CalculateTotal(IEnumerable<(int ProductId, int Quantity)> items)
    {
        decimal total = 0;
        foreach (var (productId, quantity) in items)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(items), "Количество должно быть больше нуля.");

            var product = FindById(productId)
                ?? throw new KeyNotFoundException($"Товар с Id={productId} не найден.");

            total += product.Price * quantity;
        }
        return total;
    }
}
