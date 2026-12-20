using RequestParserAndValidator.Models;

namespace RequestParserAndValidator.Services;

public static class RequestParserAndValidator
{
    public static ParsedRequest Parse(string rawInput)
    {
       // 1. Guard null/whitespace:
        //    null -> ArgumentNullException
        //    whitespace-only -> ArgumentException("Request cannot be empty.")

        if (rawInput == null)
        {
            throw new ArgumentNullException(nameof(rawInput));
        }

        if (string.IsNullOrWhiteSpace(rawInput))
        {
            throw new ArgumentException("Request cannot be empty.", nameof(rawInput));
        }

        // 2. Trim input.
        rawInput = rawInput.Trim();

        // 3. Find first space with IndexOf(' ').
        //    If <= 0 or at end -> FormatException("Expected 'METHOD /target?query'.").
        int firstSpaceIndex = rawInput.IndexOf(' ');
        if (firstSpaceIndex <= 0 || firstSpaceIndex == rawInput.Length - 1)
        {
            throw new FormatException("Expected 'METHOD /target?query'.");
        }
        
        // 4. method = substring before space, ToUpperInvariant().
        string method = rawInput.Substring(0, firstSpaceIndex).ToUpperInvariant();

        // 5. target = substring after space, Trim().
        string target = rawInput.Substring(firstSpaceIndex + 1).Trim();

        // 6. Find '?' in target:
        //    queryIndex = target.IndexOf('?')
        //    path = queryIndex >= 0 ? target.Substring(0, queryIndex) : target
        //    query = queryIndex >= 0 ? target.Substring(queryIndex + 1) : ""
        //    path = path.ToLowerInvariant()
        int queryIndex = target.IndexOf('?');
        string path = queryIndex >= 0 ? target.Substring(0, queryIndex) : target;
        string query = queryIndex >= 0 ? target.Substring(queryIndex + 1) : "";
        path = path.ToLowerInvariant();

        // 7. Parse query only if query.Length > 0:
        //    - Split on '&'
        //    - For each pair:
        //        * pair.Length == 0 -> FormatException("Empty query parameter.")
        //        * eq = pair.IndexOf('=')
        //        * eq <= 0 -> FormatException($"Malformed query parameter '{pair}'.")
        //        * key = pair.Substring(0, eq), value = pair.Substring(eq + 1)
        //        * duplicate key -> FormatException($"Duplicate parameter '{key}'.")
        //        * parameters[key] = value
        Dictionary<string, string> parameters = new Dictionary<string, string>();
        if (query.Length > 0)
        {
            string[] pairs = query.Split('&');
            foreach (string pair in pairs)
            {
                if (pair.Length == 0)
                {
                    throw new FormatException("Empty query parameter.");
                }

                int eq = pair.IndexOf('=');
                if (eq <= 0)
                {
                    throw new FormatException($"Malformed query parameter '{pair}'.");
                }

                string key = pair.Substring(0, eq);
                string value = pair.Substring(eq + 1);

                if (parameters.ContainsKey(key))
                {
                    throw new FormatException($"Duplicate parameter '{key}'.");
                }

                parameters[key] = value;
            }
        }

        // 8. Return new ParsedRequest(method, path, parameters).
        return new ParsedRequest(method, path, parameters);
    }
}