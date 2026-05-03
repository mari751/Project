

using ConsoleApp1.Enum;

namespace ConsoleApp1.Models.Items;

internal class Weapon : Equipment
{
    public int BonusDamage { get; set; }

    public override void Equipt(Character character)
    {
        character.Strength += BonusDamage;
    }

    public override void Unequipt(Character character)
    {
        character.Strength -= BonusDamage;
    }
}
