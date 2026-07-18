using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTest
{
    [Fact]
    public void NormalItem_DegradesByOneBeforeSellDate()
    {
        var items = new List<Item> { new Item { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(9, items[0].SellIn);
        Assert.Equal(19, items[0].Quality);
    }

    [Fact]
    public void NormalItem_DegradesTwiceAsFastAfterSellDate()
    {
        var items = new List<Item> { new Item { Name = "Elixir of the Mongoose", SellIn = 0, Quality = 10 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(-1, items[0].SellIn);
        Assert.Equal(8, items[0].Quality);
    }

    [Fact]
    public void NormalItem_QualityNeverGoesNegative()
    {
        var items = new List<Item> { new Item { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 0 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_IncreasesInQualityAsItAges()
    {
        var items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 5, Quality = 0 } };
        var app = new GildedRose(items);

        app.UpdateQuality();
        app.UpdateQuality();
        app.UpdateQuality();

        Assert.Equal(3, items[0].Quality);
    }

    [Fact]
    public void AgedBrie_NeverExceedsFiftyQuality()
    {
        var items = new List<Item> { new Item { Name = "Aged Brie", SellIn = 5, Quality = 49 } };
        var app = new GildedRose(items);

        app.UpdateQuality();
        app.UpdateQuality();

        Assert.Equal(50, items[0].Quality);
    }

    [Fact]
    public void Sulfuras_NeverHasToBeSoldOrDecreasesInQuality()
    {
        var items = new List<Item> { new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].SellIn);
        Assert.Equal(80, items[0].Quality);
    }

    [Theory]
    [InlineData(15, 20, 21)]
    [InlineData(10, 20, 22)]
    [InlineData(5, 20, 23)]
    [InlineData(1, 20, 23)]
    public void BackstagePasses_IncreaseInQualityAsConcertApproaches(int sellIn, int quality, int expectedQuality)
    {
        var items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = sellIn, Quality = quality } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(expectedQuality, items[0].Quality);
    }

    [Fact]
    public void BackstagePasses_QualityDropsToZeroAfterConcert()
    {
        var items = new List<Item> { new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 0, Quality = 40 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void ConjuredItem_DegradesTwiceAsFastAsNormalBeforeSellDate()
    {
        var items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 5, Quality = 10 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(8, items[0].Quality);
    }

    [Fact]
    public void ConjuredItem_DegradesFourTimesAsFastAfterSellDate()
    {
        var items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 0, Quality = 10 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(6, items[0].Quality);
    }

    [Fact]
    public void ConjuredItem_QualityNeverGoesNegative()
    {
        var items = new List<Item> { new Item { Name = "Conjured Mana Cake", SellIn = 0, Quality = 2 } };
        var app = new GildedRose(items);

        app.UpdateQuality();

        Assert.Equal(0, items[0].Quality);
    }
}
