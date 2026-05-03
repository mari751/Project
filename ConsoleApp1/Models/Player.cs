

using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Models;

internal class Player
{
    public List<Character> Characters { get; set; } = new();
    public Character ActiveCharacter { get; set; }
    public List<Item> Inventory { get; set; } = new();
    public Weapon EquippedWeapon { get; set; }
    public Armor EquippedArmor { get; set; }
}
