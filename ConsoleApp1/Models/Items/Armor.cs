

using ConsoleApp1.Enum;

namespace ConsoleApp1.Models.Items;

internal  class Armor : Equipment
{
    public int BonusDefense { get; set; }

    public override void Equipt(Character character)
    {
        character.Defense += BonusDefense;
    }

    public override void Unequipt(Character character)
    {
        character.Defense -= BonusDefense;
    }
}
