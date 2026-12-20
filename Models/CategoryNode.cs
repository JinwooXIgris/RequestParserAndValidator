namespace RequestParserAndValidator.Models;

public class CategoryNode
{
    // Data shapes definition
    public string Name { get; }
    public List<CategoryNode> SubCategories { get; } = new();

    public CategoryNode(string name)
    {
        Name = name;
    }
}