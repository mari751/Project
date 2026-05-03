

using ConsoleApp1.Enum;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Services;

internal class Battle : IBattle
{
    public void GetMaps()
    {
        Console.Clear();
        string[] maps = Map.GetNames(typeof(Map));

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("       .                  .      *        .           .       ");
        Console.WriteLine("  *             .              .              .           *   ");
        Console.WriteLine("        .            /\\                 .            .        ");
        Console.WriteLine("   .                /  \\      .               .               ");
        Console.WriteLine("          /\\       /    \\             /\\             .        ");
        Console.WriteLine("     *   /  \\     /      \\    /\\     /  \\       *             ");
        Console.WriteLine("  ______/____\\___/________\\__/  \\___/____\\_________________   ");
        Console.WriteLine("                                                              ");

        Console.Write("                O                ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("CHOOSE MAP");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("               /|\\               ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("1. [Buried Temples]");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("               / \\               ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("2. [Ash Wastelands]");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("                                 ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("3. [Swamps]");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  _____________________________  ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("4. [Floating Ruins]");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  __________");

        Console.Write("                                 ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("5. [Go Back]");

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("\n Your Choice: ");
        
    }
}
