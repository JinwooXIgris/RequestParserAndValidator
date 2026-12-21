using RequestParserAndValidator.Services;
using RequestParser = RequestParserAndValidator.Services.RequestParserAndValidator;

var categoryRoot = CategoryTreeService.BuildSampleTree();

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

        if (request.Method == "GET" && request.Path == "/categories")
        {
            CategoryTreeService.PrintCategories(categoryRoot);
            continue;
        }

        Console.WriteLine($"Method: {request.Method}");
        Console.WriteLine($"Path:   {request.Path}");
        foreach (var kv in request.Parameters)
            Console.WriteLine($"  {kv.Key} = {kv.Value}");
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
}
