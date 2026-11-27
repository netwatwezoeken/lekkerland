namespace GildedRoseKata.Core;

public class InventoryItem
{
    public string Name { get; set; }
    public int SellIn { get; set; }
    public int Quality { get; set; }
}

public sealed record DailyInventory(
    DateOnly Date,
    IReadOnlyList<InventoryItem> Items
    );
