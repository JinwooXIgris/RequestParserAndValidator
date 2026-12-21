using RequestParserAndValidator.Models;

namespace RequestParserAndValidator.Services;

public class InventoryService
{
    private readonly List<Product> _products = new();

    public void AddProduct(string name, decimal price, int qty)
    {
        if (_products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException($"Product '{name}' already exists.");

        _products.Add(new Product { Name = name, Price = price, Quantity = qty });
        Console.WriteLine($"Added {name} (price {price}, qty {qty}).");
    }

    public void ListProducts()
    {
        if (_products.Count == 0) { Console.WriteLine("No products."); return; }
        foreach (var p in _products)
            Console.WriteLine($"{p.Name} | price {p.Price} | qty {p.Quantity}");
    }

    public void FindProduct(string name)
    {
        var p = _products.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Product '{name}' not found.");
        Console.WriteLine($"{p.Name} | price {p.Price} | qty {p.Quantity}");
    }

    public void UpdateProduct(string name, decimal price, int? qty = null)
    {
        var p = _products.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Product '{name}' not found.");
        p.Price = price;
        if (qty.HasValue) p.Quantity = qty.Value;
        Console.WriteLine($"Updated {p.Name}.");
    }

    public void RemoveProduct(string name)
    {
        var p = _products.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Product '{name}' not found.");
        _products.Remove(p);
        Console.WriteLine($"Removed {p.Name}.");
    }

    public void CalculateOrderTotal()
    {
        var total = _products.Sum(p => p.Price * p.Quantity);
        Console.WriteLine($"Order total: {total}");
    }
}
