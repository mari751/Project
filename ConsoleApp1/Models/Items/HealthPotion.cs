

using ConsoleApp1.Enum;

namespace ConsoleApp1.Models.Items;

internal class HealthPotion : Consumable
{
    public int HealAmount { get; set; }

    public override void Use(Character user, Enemy enemy)
    {
        user.Health += HealAmount;
    }
}