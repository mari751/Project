

using ConsoleApp1.Enum;
using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Models;

internal class Enemy
{
    public string Name { get; set; }
    public int Level { get; set; }
    public int Strength { get; set; }
    public string Description { get; set; }
    public int Health { get; set; }
    public Element Element { get; set; }
    public Map Map { get; set; }
    public int DropCount { get; set; }
    public bool HasKilled = false;

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
            Health = 0;
    }
}
