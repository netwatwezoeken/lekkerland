using GildedRoseKata.Core;

namespace GildedRoseKata.Tests;

public class TestRunner
{
    public static void Run(string[] args)
    {
        Console.WriteLine("HELLO!");

        IList<InventoryItem> InventoryItems = new List<InventoryItem>
        {
            new InventoryItem {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
            new InventoryItem {Name = "Aged Brie", SellIn = 2, Quality = 0},
            new InventoryItem {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
            new InventoryItem {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
            new InventoryItem {Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80},
            new InventoryItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 15,
                Quality = 20
            },
            new InventoryItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 49
            },
            new InventoryItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 49
            },
            // this conjured InventoryItem does not work properly yet
            new InventoryItem {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
        };

        var app = new GildedRose(InventoryItems);

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        for (var i = 0; i < days; i++)
        {
            Console.WriteLine("-------- day " + i + " --------");
            Console.WriteLine("name, sellIn, quality");
            for (var j = 0; j < InventoryItems.Count; j++)
            {
                Console.WriteLine(InventoryItems[j].Name + ", " + InventoryItems[j].SellIn + ", " + InventoryItems[j].Quality);
            }
            Console.WriteLine("");
            app.UpdateQuality();
        }
    }
}