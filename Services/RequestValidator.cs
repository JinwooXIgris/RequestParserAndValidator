using System.Globalization;
using RequestParserAndValidator.Models;

namespace RequestParserAndValidator.Services;

public static class RequestValidator
{
    private static readonly HashSet<string> AllowedMethods = new()
    {
        "GET", "POST", "PUT", "DELETE"
    };

    public static void Validate(ParsedRequest request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        if (!AllowedMethods.Contains(request.Method))
        {
            throw new ArgumentException($"Unsupported method: {request.Method}");
        }

        if (string.IsNullOrWhiteSpace(request.Path) || !request.Path.StartsWith('/'))
        {
            throw new ArgumentException($"Invalid path: '{request.Path}'");
        }

        ValidateIntParameter(request, "id");
        ValidateIntParameter(request, "qty");
        ValidateDecimalParameter(request, "price");
    }

    private static void ValidateIntParameter(ParsedRequest request, string key)
    {
        if (request.Parameters.TryGetValue(key, out var raw) &&
            !int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            throw new FormatException($"Parameter '{key}' must be an integer, got '{raw}'.");
        }
    }

    private static void ValidateDecimalParameter(ParsedRequest request, string key)
    {
        if (request.Parameters.TryGetValue(key, out var raw) &&
            (raw.Contains(NumberFormatInfo.InvariantInfo.NumberGroupSeparator, StringComparison.Ordinal) ||
             !decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out _)))
        {
            throw new FormatException($"Parameter '{key}' must be a decimal, got '{raw}'.");
        }
    }
}