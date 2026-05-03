using ConsoleApp1.Enum;

namespace ConsoleApp1.Models.Items;

internal abstract class Item
{
    public string Name { get; set; }
    public Rarity Rarity { get; set; }
}
