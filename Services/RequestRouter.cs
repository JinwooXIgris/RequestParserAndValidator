using System.Globalization;
using RequestParserAndValidator.Models;

namespace RequestParserAndValidator.Services;

public class RequestRouter
{
    private readonly InventoryService _inventory;
    private readonly CategoryNode _categoryRoot;

    public RequestRouter(InventoryService inventory, CategoryNode categoryRoot)
    {
        _inventory = inventory;
        _categoryRoot = categoryRoot;
    }

    public void Route(ParsedRequest request)
    {
        switch (request.Method)
        {
            case "GET":
                if (request.Path == "/categories") { CategoryTreeService.PrintCategories(_categoryRoot); return; }
                if (request.Path == "/total") { _inventory.CalculateOrderTotal(); return; }
                if (request.Path == "/products")
                {
                    if (request.Parameters.ContainsKey("name"))
                        _inventory.FindProduct(RequireParam(request, "name"));
                    else
                        _inventory.ListProducts();
                    return;
                }
                break;

            case "POST":
                if (request.Path == "/products")
                {
                    _inventory.AddProduct(
                        RequireParam(request, "name"),
                        GetDecimal(request, "price"),
                        GetInt(request, "qty"));
                    return;
                }
                break;

            case "PUT":
                if (request.Path == "/products")
                {
                    var qty = request.Parameters.ContainsKey("qty") ? GetInt(request, "qty") : (int?)null;
                    _inventory.UpdateProduct(RequireParam(request, "name"), GetDecimal(request, "price"), qty);
                    return;
                }
                break;

            case "DELETE":
                if (request.Path == "/products")
                {
                    _inventory.RemoveProduct(RequireParam(request, "name"));
                    return;
                }
                break;
        }

        throw new ArgumentException($"Unknown route: {request.Method} {request.Path}");
    }

    private static string RequireParam(ParsedRequest r, string key)
    {
        if (!r.Parameters.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Missing required parameter '{key}'.");
        return value;
    }

    private static int GetInt(ParsedRequest r, string key)
    {
        var raw = RequireParam(r, key);
        if (!int.TryParse(raw, out var value))
            throw new FormatException($"Parameter '{key}' must be an integer, got '{raw}'.");
        return value;
    }

    private static decimal GetDecimal(ParsedRequest r, string key)
    {
        var raw = RequireParam(r, key);
        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            throw new FormatException($"Parameter '{key}' must be a decimal, got '{raw}'.");
        return value;
    }
}
