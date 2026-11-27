using GildedRoseKata.Core;

namespace GildedRoseKata.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GildedRose", "inventory.db");
        Application.Run(new InventoryForm(new InventoryStore(path), path));
    }
}
