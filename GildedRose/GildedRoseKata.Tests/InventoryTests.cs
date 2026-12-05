using GildedRoseKata.Core;

namespace GildedRoseKata.Tests;

public class GildedRoseTest
{
    [Fact]
    public void foo()
    {
        IList<InventoryItem> items = new List<InventoryItem> { new InventoryItem{ Name = "foo", SellIn = 0, Quality = 4 } };
        GildedRose app = new GildedRose(items);
        app.UpdateQuality();
        Assert.Equal("foo", items[0].Name);
        Assert.Equal(2, items[0].Quality);
    }
}