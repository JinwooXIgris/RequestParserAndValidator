using RequestParserAndValidator.Services;
using RequestParser = RequestParserAndValidator.Services.RequestParserAndValidator;

var categoryRoot = CategoryTreeService.BuildSampleTree();
var inventory = new InventoryService();
var router = new RequestRouter(inventory, categoryRoot);

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (input is null) break;
    if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

    try
    {
        var request = RequestParser.Parse(input);
        RequestValidator.Validate(request);
        router.Route(request);
    }
    catch (ArgumentException ex)
    {
        // Also catches ArgumentNullException (it derives from ArgumentException).
        Console.WriteLine($"Bad request: {ex.Message}");
        ErrorLogger.LogError(input, ex);
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Malformed input: {ex.Message}");
        ErrorLogger.LogError(input, ex);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
        ErrorLogger.LogError(input, ex);
    }
    finally
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Request completed.");
        Console.ResetColor();
    }
}
