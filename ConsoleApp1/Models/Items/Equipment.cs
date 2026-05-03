
namespace ConsoleApp1.Models.Items;

internal abstract class Equipment : Item
{
    public abstract void Equipt(Character character);
    public abstract void Unequipt(Character character);
}
