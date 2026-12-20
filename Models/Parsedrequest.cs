namespace RequestParserAndValidator.Models;

public class ParsedRequest
{
    // Properties definition
    public string Method { get; }
    public string Path { get; }
    public Dictionary<string, string> Parameters { get; }

    public ParsedRequest (string method, string path, Dictionary<string, string> parameters)
    {
        Method = method;
        Path = path;
        Parameters = parameters;
    }
}