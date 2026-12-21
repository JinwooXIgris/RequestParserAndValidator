using RequestParserAndValidator.Models;

namespace RequestParserAndValidator.Services;

public static class CategoryTreeService
{
    public static CategoryNode BuildSampleTree()
    {
        var store = new CategoryNode("Store");
        var powerTools = new CategoryNode("Power Tools");
        var handTools = new CategoryNode("Hand Tools");

        powerTools.SubCategories.Add(new CategoryNode("Drills"));
        powerTools.SubCategories.Add(new CategoryNode("Saws"));
        handTools.SubCategories.Add(new CategoryNode("Hammers"));
        handTools.SubCategories.Add(new CategoryNode("Wrenches"));

        store.SubCategories.Add(powerTools);
        store.SubCategories.Add(handTools);

        return store;
    }

    public static void PrintCategories(CategoryNode node, int indentLevel = 0)
    {
        Console.WriteLine(new string(' ', indentLevel * 2) + node.Name);
        foreach (var child in node.SubCategories)
        {
            PrintCategories(child, indentLevel + 1);
        }
    }
}
