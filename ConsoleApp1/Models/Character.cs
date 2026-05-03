

using ConsoleApp1.Enum;
using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Models;

internal class Character : Item
{
    public string Description { get; set; }
    public int Id { get; set; }
    public int Strength { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; } 
    public int Defense { get; set; } = 0;
    public Element Element { get; set; }
}
