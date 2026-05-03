using ConsoleApp1.Enum;
using ConsoleApp1.Models;
using ConsoleApp1.Models.Items;

namespace ConsoleApp1.Services;

internal class GameService
{



    public List<Character> Characters = new List<Character>
    {
        new Character
        {
            Id = 1,
            Name = "Flame Swordsman",
            Description = "A warrior born from volcanic ashes.",
            Strength = 12,
            Health = 80,
            MaxHealth = 80,
            Defense = 0,
            Element = Element.Fire,
            Rarity = Rarity.Common
        },
        
        new Character
        {
            Id = 2,
            Name = "Aqua Archer",
            Description = "Swift hunter of the ocean winds.",
            Strength = 10,
            Health = 75,
            MaxHealth = 75,
            Defense = 0,
            Element = Element.Water,
            Rarity = Rarity.Common
        },

        new Character
        {
            Id = 3,
            Name = "Stone Guardian",
            Description = "Unmoving protector carved from mountain rock.",
            Strength = 9,
            Health = 110,
            MaxHealth = 110,
            Defense = 2,
            Element = Element.Earth,
            Rarity = Rarity.Uncommon
        },

        new Character
        {
            Id = 4,
            Name = "Wind Dancer",
            Description = "Moves faster than sight itself.",
            Strength = 11,
            Health = 70,
            MaxHealth = 70,
            Defense = 0,
            Element = Element.Air,
            Rarity = Rarity.Uncommon
        },

        new Character
        {
            Id = 5,
            Name = "Blazing Monk",
            Description = "Channels inner fire into every strike.",
            Strength = 15,
            Health = 85,
            MaxHealth = 85,
            Defense = 1,
            Element = Element.Fire,
            Rarity = Rarity.Rare
        },

        new Character
        {
            Id = 6,
            Name = "Tidal Blade",
            Description = "A swordsman blessed by ocean spirits.",
            Strength = 14,
            Health = 90,
            MaxHealth = 90,
            Defense = 1,
            Element = Element.Water,
            Rarity = Rarity.Rare
        },

        new Character
        {
            Id = 7,
            Name = "Earth Titan",
            Description = "A walking fortress of stone and willpower.",
            Strength = 16,
            Health = 140,
            MaxHealth = 140,
            Defense = 4,
            Element = Element.Earth,
            Rarity = Rarity.Epic
        },

        new Character
        {
            Id = 8,
            Name = "Storm Assassin",
            Description = "Strikes like lightning, disappears like wind.",
            Strength = 18,
            Health = 85,
            MaxHealth = 85,
            Defense = 1,
            Element = Element.Air,
            Rarity = Rarity.Epic
        },

        new Character
        {
            Id = 9,
            Name = "Inferno Knight",
            Description = "A legendary warrior engulfed in eternal flame.",
            Strength = 35,
            Health = 120,
            MaxHealth = 120,
            Defense = 3,
            Element = Element.Fire,
            Rarity = Rarity.Legendary
        },

        new Character
        {
            Id = 10,
            Name = "Tempest Sovereign",
            Description = "Master of all winds, ruler of storms.",
            Strength = 40,
            Health = 130,
            MaxHealth = 130,
            Defense = 3,
            Element = Element.Air,
            Rarity = Rarity.Legendary
        }
    };

    public List<Weapon> Weapons = new List<Weapon>
    {
        new Weapon
        {
            Name = "Rusty Dagger",
            BonusDamage = 5,
            Rarity = Rarity.Common
        },

        new Weapon
        {
            Name = "Iron Sword",
            BonusDamage = 10,
            Rarity = Rarity.Common
        },

        new Weapon
        {
            Name = "Hunter's Blade",
            BonusDamage = 15,
            Rarity = Rarity.Uncommon
        },

        new Weapon
        {
            Name = "Flame Katana",
            BonusDamage = 20,
            Rarity = Rarity.Rare
        },

        new Weapon
        {
            Name = "Storm Cleaver",
            BonusDamage = 25,
            Rarity = Rarity.Epic
        },

        new Weapon
        {
            Name = "Void Reaper",
            BonusDamage = 30,
            Rarity = Rarity.Legendary
        }
    };

    public List<Armor> Armors = new List<Armor>
    {
        new Armor
        {
            Name = "Cloth Tunic",
            BonusDefense = 5,
            Rarity = Rarity.Common
        },

        new Armor
        {
            Name = "Leather Vest",
            BonusDefense = 10,
            Rarity = Rarity.Common
        },

        new Armor
        {
            Name = "Iron Chestplate",
            BonusDefense = 15,
            Rarity = Rarity.Uncommon
        },

        new Armor
        {
            Name = "Steel Armor",
            BonusDefense = 20,
            Rarity = Rarity.Uncommon
        },

        new Armor
        {
            Name = "Knight Plate",
            BonusDefense = 25,
            Rarity = Rarity.Rare
        },

        new Armor
        {
            Name = "Dragon Scale Armor",
            BonusDefense = 30,
            Rarity = Rarity.Rare
        },

        new Armor
        {
            Name = "Shadow Cloak",
            BonusDefense = 35,
            Rarity = Rarity.Epic
        },

        new Armor
        {
            Name = "Titan Armor",
            BonusDefense = 40,
            Rarity = Rarity.Epic
        },

        new Armor
        {
            Name = "Celestial Plate",
            BonusDefense = 45,
            Rarity = Rarity.Legendary
        },

        new Armor
        {
            Name = "Godforge Armor",
            BonusDefense = 45,
            Rarity = Rarity.Legendary
        }
    };

    public List<HealthPotion> HealthPotions = new List<HealthPotion>
    {
        new HealthPotion
        {
            Name = "Health Potion",
            HealAmount = 10,
            Rarity = Rarity.Common
        },


        new HealthPotion
        {
            Name = "Health Potion",
            HealAmount = 20,
            Rarity = Rarity.Uncommon
        },


        new HealthPotion
        {
            Name = "Health Potion",
            HealAmount = 30,
            Rarity = Rarity.Rare
        },


        new HealthPotion
        {
            Name = "Health Potion",
            HealAmount = 40,
            Rarity = Rarity.Epic
        },

        new HealthPotion
        {
            Name = "Health Potion",
            HealAmount = 50,
            Rarity = Rarity.Legendary
        }
    };

    public List<Poison> Poisons = new List<Poison>
    {
        new Poison
        {
            Name = "Poison",
            Damage = 10,
            Rarity = Rarity.Common
        },

        new Poison
        {
            Name = "Poison",
            Damage = 20,
            Rarity = Rarity.Uncommon
        },

        new Poison
        {
            Name = "Poison",
            Damage = 30,
            Rarity = Rarity.Rare
        },

        new Poison
        {
            Name = "Poison",
            Damage = 40,
            Rarity = Rarity.Epic
        },

        new Poison
        {
            Name = "Poison",
            Damage = 50,
            Rarity = Rarity.Legendary
        }
    };

    public List<Enemy> Enemies = new List<Enemy>()
    {
        new Enemy
        {
            Name = "Mummy",
            Level = 1,
            Strength = 15,
            Description = "unnatural preservation, invoking a sense of ancient dread, unstoppable vengeance, and the violation of death.",
            Element = Element.Earth,
            Map = Map.burried_temples,
            Health = 60,
            DropCount = 1

        },
        new Enemy
        {
            Name = "Stone Guardian",
            Level = 2,
            Strength = 25,
            Description = "Silent stone guardians watch, cracked eyes hinting they still move.",
            Element = Element.Earth,
            Map = Map.burried_temples,
            Health = 90,
            DropCount = 2
        },

        new Enemy
        {
            Name = "Charred skeleton",
            Level = 1,
            Strength = 15,
            Description = "Charred skeletons linger, blackened bones whispering of fire’s agony.",
            Element = Element.Fire,
            Map = Map.Ash_wastelands,
            Health = 60,
            DropCount = 1
        },
        new Enemy
        {
            Name = "Smoke Demon",
            Level = 2,
            Strength = 25,
            Description = "Smoke demons coil, shifting shadows with burning eyes and suffocating hunger.",
            Element = Element.Fire,
            Map = Map.Ash_wastelands,
            Health = 90,
            DropCount = 2
        },
        new Enemy
        {
            Name = "Sludge Monster",
            Level = 1,
            Strength = 15,
            Description = "Sludge monster oozes forward, reeking decay swallowing anything in its path",
            Element = Element.Water,
            Map = Map.Ash_wastelands,
            Health = 60,
            DropCount = 1
        },

        new Enemy
        {
            Name = "Giant Praying Mantis.",
            Level = 2,
            Strength = 25,
            Description = "Jagged, ten-foot armor; cold, compound eyes watching as you're eaten alive.",
            Element = Element.Water,
            Map = Map.Ash_wastelands,
            Health = 90,
            DropCount = 2
        },
        new Enemy
        {
            Name = "Giant Praying Mantis.",
            Level = 2,
            Strength = 25,
            Description = "Jagged, ten-foot armor; cold, compound eyes watching as you're eaten alive.",
            Element = Element.Water,
            Map = Map.Ash_wastelands,
            Health = 90,
            DropCount = 2
        },

        new Enemy
        {
            Name = "Cloud-Mimic",
            Level = 1,
            Strength = 15,
            Description = "The sky itself folds around you, a suffocating, living shroud.",
            Element = Element.Air,
            Map = Map.Floating_ruins,
            Health = 60,
            DropCount = 1
        },
        new Enemy
        {
            Name = "Zephyr-Stalker",
            Level = 2,
            Strength = 25,
            Description = "Invisible gusts shove you off crumbling edges into the abyss.",
            Element = Element.Air,
            Map = Map.Floating_ruins,
            Health = 90,
            DropCount = 2
        },
    };

}