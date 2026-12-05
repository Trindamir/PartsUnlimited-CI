using PartsUnlimited.Web.Services;
using Xunit;

namespace PartsUnlimited.Tests;

public class ProductCatalogTests
{
    private readonly ProductCatalog _catalog = new();

    [Fact]
    public void GetAll_ReturnsNonEmptyCatalog()
    {
        Assert.NotEmpty(_catalog.GetAll());
    }

    [Fact]
    public void GetByCategory_IgnoresCase()
    {
        var items = _catalog.GetByCategory("тормоза");

        Assert.Equal(2, items.Count);
        Assert.All(items, p => Assert.Equal("Тормоза", p.Category));
    }

    [Fact]
    public void FindById_UnknownId_ReturnsNull()
    {
        Assert.Null(_catalog.FindById(999));
    }

    [Fact]
    public void Product_WithZeroStock_IsNotInStock()
    {
        var oil = _catalog.FindById(4)!;

        Assert.False(oil.InStock);
    }

    [Fact]
    public void CalculateTotal_SumsPriceTimesQuantity()
    {
        // 2 × 2490 + 4 × 450 = 6780
        var total = _catalog.CalculateTotal([(1, 2), (6, 4)]);

        Assert.Equal(6780m, total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void CalculateTotal_NonPositiveQuantity_Throws(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _catalog.CalculateTotal([(1, quantity)]));
    }

    [Fact]
    public void CalculateTotal_UnknownProduct_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() => _catalog.CalculateTotal([(42, 1)]));
    }
}
