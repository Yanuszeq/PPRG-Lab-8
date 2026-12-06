using InventoryItem = DungeonOrganizer.Items.Item;
using MapItem = DungeonOrganizer.World.Item;
using DungeonOrganizer.Characters;
using DungeonOrganizer.UI;

Player player = new Player("Ada", 100);
Enemy enemy = new Enemy("Goblin", 30);
InventoryItem item = new InventoryItem("Mikstura", 15);
DungeonOrganizer.Items.Weapon weapon = 
    new DungeonOrganizer.Items.Weapon("Miecz", 8);

GamePrinter.ShowHeader("Dungeon Organizer");
GamePrinter.ShowCharacter(player.Name, player.Health);
GamePrinter.ShowCharacter(enemy.Name, enemy.Health);
GamePrinter.ShowItem(item.Name, item.Price);
Console.WriteLine($"{weapon.Name} zadaje {weapon.Damage} obrażeń.");

