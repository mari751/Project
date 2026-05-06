using ConsoleApp1.Enum;
using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;
using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Services;

internal class Battle : IBattle
{
    private readonly GameService _gameService;
    private readonly DropService _dropService;
    private readonly Player _player;

    private Dictionary<Map, int> _mapProgress = new Dictionary<Map, int>();

    public Battle(GameService gameService, DropService dropService, Player player)
    {
        _gameService = gameService;
        _dropService = dropService;
        _player = player;

        foreach (Map map in System.Enum.GetValues(typeof(Map)))
            _mapProgress[map] = 1;
    }

    public void ChooseMapAndStart()
    {
        if (_player.ActiveCharacter == null && _player.Characters.Count > 0)
            _player.ActiveCharacter = _player.Characters[0];

        while (true)
        {
            GetMaps();

            string input = Console.ReadLine();

            Map map;

            switch (input)
            {
                case "1": map = Map.burried_temples; break;
                case "2": map = Map.Ash_wastelands; break;
                case "3": map = Map.swamps; break;
                case "4": map = Map.Floating_ruins; break;
                case "5": return;
                default: continue;
            }

            ShowEnemies(map);
        }
    }

    private void GetMaps()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("       .                  .      *        .           .");
        Console.WriteLine("  *             .              .              .           *");
        Console.WriteLine("        .            /\\                 .            .");
        Console.WriteLine("   .                /  \\      .               .");
        Console.WriteLine("          /\\       /    \\             /\\             .");
        Console.WriteLine("     *   /  \\     /      \\    /\\     /  \\       *");
        Console.WriteLine("  ______/____\\___/________\\__/  \\___/____\\_________________");

        Console.WriteLine();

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

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("                                 5. [Go Back]");

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("\n Your Choice: ");
    }

    private void ShowEnemies(Map map)
    {
        while (true)
        {
            Console.Clear();

            var enemies = _gameService.Enemies
                .Where(e => e.Map == map)
                .OrderBy(e => e.Level)
                .ToList();

            int unlocked = _mapProgress[map];

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("       .                  .      *        .           .");
            Console.WriteLine("  *             .              .              .           *");
            Console.WriteLine("        .            /\\                 .            .");
            Console.WriteLine("   .                /  \\      .               .");
            Console.WriteLine("          /\\       /    \\             /\\             .");
            Console.WriteLine("     *   /  \\     /      \\    /\\     /  \\       *");
            Console.WriteLine("  ______/____\\___/________\\__/  \\___/____\\_________________");
            Console.WriteLine();

            Console.Write("                O                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"ENEMIES - {map}");

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];

                Console.ForegroundColor = ConsoleColor.White;

                if (i == 0)
                    Console.Write("               /|\\               ");
                else
                    Console.Write("               / \\               ");

                Console.ForegroundColor = ConsoleColor.Cyan;

                if (e.Level > unlocked)
                    Console.WriteLine($"{i + 1}. [{e.Name}] (Lvl {e.Level}) [LOCKED]");
                else
                    Console.WriteLine($"{i + 1}. [{e.Name}] (Lvl {e.Level})");
            }

            Console.WriteLine("                                 0. [Go Back]");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n Your Choice: ");

            string input = Console.ReadLine();

            if (input == "0")
                return;

            if (!int.TryParse(input, out int choice))
                continue;

            if (choice < 1 || choice > enemies.Count)
                continue;

            var enemy = enemies[choice - 1];

            if (enemy.Level > unlocked)
                continue;

            bool win = RunCombat(enemy);

            if (win)
            {
                _mapProgress[map] = Math.Min(_mapProgress[map] + 1, 3);
            }
        }
    }

    private bool RunCombat(Enemy enemy)
    {
        var hero = _player.ActiveCharacter;
        int enemyHp = enemy.Health;

        hero.Health = hero.MaxHealth;

        while (hero.Health > 0 && enemyHp > 0)
        {
            Console.Clear();

            Console.WriteLine($"--- {hero.Name} vs {enemy.Name} ---");
            Console.WriteLine($"{hero.Name} HP: {hero.Health}/{hero.MaxHealth}");
            Console.WriteLine($"{enemy.Name} HP: {enemyHp}/{enemy.Health}");
            Console.WriteLine();
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Flee");
            Console.Write("\nChoice: ");

            string input = Console.ReadLine();

            if (input == "1")
            {
                int dmgToEnemy = hero.Strength;
                enemyHp -= dmgToEnemy;

                Console.WriteLine($"\nYou dealt {dmgToEnemy} damage!");

                if (enemyHp <= 0)
                    break;

                int dmgToHero = Math.Max(1, enemy.Strength - hero.Defense);
                hero.Health -= dmgToHero;

                Console.WriteLine($"{enemy.Name} dealt {dmgToHero} damage to you!");

                Console.ReadKey();
            }
            else if (input == "2")
            {
                Console.WriteLine("\nYou fled the battle...");
                Console.ReadKey();
                return false;
            }
        }

        if (hero.Health > 0 && enemyHp <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nVictory! {enemy.Name} defeated.");
            Console.ResetColor();

            for (int i = 0; i < enemy.DropCount; i++)
            {
                var drop = _dropService.GetRandomDrop();
                _player.Inventory.Add(drop);
                Console.WriteLine($"Dropped: {drop.Name}!");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();

            hero.Health = hero.MaxHealth;
            return true;
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nYou were defeated...");
        Console.ResetColor();

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();

        hero.Health = hero.MaxHealth;
        return false;
    }
}