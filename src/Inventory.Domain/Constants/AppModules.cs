namespace Inventory.Domain.Constants;

public static class AppModules
{
    public const string Catalogue = "Catalogue";
    public const string Category  = "Category";
    public const string Inventory = "Inventory";
    public const string Party     = "Party";
    public const string Design    = "Design";
    public const string Program   = "Program";
    public const string Dispatch  = "Dispatch";
    public const string B2BUsers  = "B2BUsers";

    public static readonly IReadOnlyList<string> All =
        [Catalogue, Category, Inventory, Party, Design, Program, Dispatch, B2BUsers];
}
