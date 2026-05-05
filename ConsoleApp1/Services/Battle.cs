

using ConsoleApp1.Enum;
using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;

namespace ConsoleApp1.Services;

internal class Battle : IBattle
{
    private readonly GameService _gameService; 
    public Battle(GameService gameService)
    {
        _gameService = gameService; 
    }
    private  void GetMaps()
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
    private void GetEnemies(Map map) {

        var enemies = _gameService.Enemies;
        List<Enemy> selectedEnemies = enemies.Where(e => e.Map == map).ToList(); 
    }
    public void ChooseMapAndStart() { 

        GetMaps(); string input = Console.ReadLine(); 
        Map SelectedMap;

        switch (input) 
        {
            case "1": SelectedMap = Map.burried_temples; break;
            case "2": SelectedMap = Map.Ash_wastelands; break;
            case "3": SelectedMap = Map.swamps; break;
            case "4": SelectedMap = Map.Floating_ruins; break; 
            case "5": return; 
            default: Console.WriteLine("Invalid choice. Please select a valid map."); return; 
        } 
        GetEnemies(SelectedMap); }
}
