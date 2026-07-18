using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    static readonly Dictionary<string, IItemUpdater> Updaters = new()
    {
        { "Aged Brie", new AgedBrieUpdater() },
        { "Sulfuras, Hand of Ragnaros", new SulfurasUpdater() },
        { "Backstage passes to a TAFKAL80ETC concert", new BackstagePassUpdater() },
        { "Conjured Mana Cake", new ConjuredItemUpdater() },
    };

    static readonly IItemUpdater DefaultUpdater = new NormalItemUpdater();

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            var updater = Updaters.TryGetValue(item.Name, out var found) ? found : DefaultUpdater;
            updater.Update(item);
        }
    }
}

interface IItemUpdater
{
    void Update(Item item);
}

class NormalItemUpdater : IItemUpdater
{
    protected virtual int DegradeRate => 1;

    public void Update(Item item)
    {
        var amount = item.SellIn <= 0 ? DegradeRate * 2 : DegradeRate;
        item.Quality = System.Math.Max(0, item.Quality - amount);
        item.SellIn--;
    }
}

class ConjuredItemUpdater : NormalItemUpdater
{
    protected override int DegradeRate => 2;
}

class AgedBrieUpdater : IItemUpdater
{
    public void Update(Item item)
    {
        var amount = item.SellIn <= 0 ? 2 : 1;
        item.Quality = System.Math.Min(50, item.Quality + amount);
        item.SellIn--;
    }
}

class BackstagePassUpdater : IItemUpdater
{
    public void Update(Item item)
    {
        if (item.SellIn <= 0)
        {
            item.Quality = 0;
        }
        else if (item.SellIn <= 5)
        {
            item.Quality = System.Math.Min(50, item.Quality + 3);
        }
        else if (item.SellIn <= 10)
        {
            item.Quality = System.Math.Min(50, item.Quality + 2);
        }
        else
        {
            item.Quality = System.Math.Min(50, item.Quality + 1);
        }

        item.SellIn--;
    }
}

class SulfurasUpdater : IItemUpdater
{
    public void Update(Item item)
    {
        // legendary item, sits in the vault untouched
    }
}
