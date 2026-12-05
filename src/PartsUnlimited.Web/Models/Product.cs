namespace PartsUnlimited.Web.Models;

/// <summary>Товар (автозапчасть) из каталога магазина.</summary>
public sealed record Product(int Id, string Title, string Category, decimal Price, int Stock)
{
    public bool InStock => Stock > 0;
}
