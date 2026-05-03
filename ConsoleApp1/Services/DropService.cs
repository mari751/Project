using ConsoleApp1.Enum;
using ConsoleApp1.Models;
using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Services;

internal class DropService
{
    private GameService _gameService;
    private Random _random = new Random();

    public DropService(GameService gameService)
    {
        _gameService = gameService;
    }

    public Item GetRandomDrop()
    {
        int roll = _random.Next(100);

        if (roll < 10) 
            return GetRandomFromList(_gameService.Characters);

        if (roll < 35) 
            return GetRandomFromList(_gameService.HealthPotions);

        if (roll < 60) 
            return GetRandomFromList(_gameService.Poisons);

        if (roll < 80)
            return GetRandomFromList(_gameService.Weapons);

        return GetRandomFromList(_gameService.Armors); 
    }

    private T GetRandomFromList<T>(List<T> list) where T : Item
    {
        var rarity = GetRandomRarity();

        var filtered = list.Where(x => x.Rarity == rarity).ToList();

        if (filtered.Count == 0)
            filtered = list;

        return filtered[_random.Next(filtered.Count)];
    }

    private Rarity GetRandomRarity()
    {
        int roll = _random.Next(100);

        if (roll < 35)
            return Rarity.Common;

        if (roll < 60)
            return Rarity.Uncommon;

        if (roll < 80)
            return Rarity.Rare;

        if (roll < 95)
            return Rarity.Epic;

        return Rarity.Legendary;
    }
}