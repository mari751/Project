


using ConsoleApp1.Enum;

namespace ConsoleApp1.Models.Items;

internal class Poison : Consumable
{
    public int Damage { get; set; }
    public override void Use(Character user, Enemy enemy)
    {
        enemy.TakeDamage(Damage);
    }
}
