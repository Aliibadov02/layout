using layout.Models;

namespace layout.Data;

public static class ProductRepository
{
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Keyboard", Price = 45, Description = "Mechanical" },
        new Product { Id = 2, Name = "Mouse", Price = 25, Description = "Wireless" },
        new Product { Id = 3, Name = "Monitor", Price = 220, Description = "24 inch IPS" }
    };

    private static int _nextId = 4;

    public static List<Product> GetAll() => _products;

    public static Product? GetById(int id) =>
        _products.FirstOrDefault(x => x.Id == id);

    public static List<Product> GetByPrice(decimal min, decimal max) =>
        _products.Where(x => x.Price >= min && x.Price <= max).ToList();

    public static void Add(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);
    }

    public static bool Remove(int id)
    {
        var p = GetById(id);
        if (p is null) return false;
        _products.Remove(p);
        return true;
    }
}
