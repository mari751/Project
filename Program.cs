using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;
using ConsoleApp1.Services;

//var gameService = new GameService();
//var dropService = new DropService(gameService);
//IBattle battleService = new Battle(gameService);


var gameService = new GameService();
var dropService = new DropService(gameService);
Player player = new Player();

IBattle battleService = new Battle(gameService, dropService, player);




var starterCharacter = gameService.Characters[new Random().Next(gameService.Characters.Count)];

//Player player = new Player();
player.Characters.Add(starterCharacter);
bool isRunning = true;

while (isRunning)
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Welcome! Your Starter Character: {starterCharacter.Name} [{starterCharacter.Rarity}]");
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
    Console.WriteLine("MENU");

    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("               /|\\               ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("1. [Go Battle]");

    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("               / \\               ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("2. [See Inventory]");

    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("                                 ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("3. [Customize]");

    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("  _____________________________  ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("4. [Admin Mode]");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("  __________");

    Console.Write("                                 ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("5. [Exit]");

    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine("\n Your Choice: ");
    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            battleService.ChooseMapAndStart();
            break;

    }
}
