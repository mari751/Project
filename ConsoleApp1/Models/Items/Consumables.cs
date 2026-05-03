

namespace ConsoleApp1.Models.Items;

internal abstract class Consumable : Item
{
    public abstract void Use(Character character, Enemy enemy);
}
