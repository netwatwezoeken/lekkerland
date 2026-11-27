# Gilded Rose daily inventory

Windows Forms and .NET MAUI applications for tracking Gilded Rose inventory, with an independent SQLite snapshot for every date. Both front ends share the same .NET 10 core library.

## Run on Windows

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then from this directory run:

```powershell
dotnet run --project GildedRose.WinForms
```

Add items, edit their names, sell-by days and quality, then **Save day**. **Advance day** creates the following day's snapshot using the Gilded Rose rules; save edits before advancing. Select a date to review or edit any saved day. Advancing never overwrites an existing day. Data lives at `%LOCALAPPDATA%\GildedRose\inventory.db` and persists across launches. Back up that file to preserve your records.

Special item names: `Aged Brie`, `Sulfuras, Hand of Ragnaros`, names beginning `Backstage passes`, and names beginning `Conjured`. All other items use normal degradation.

Run the automated rule and persistence tests with `dotnet test GildedRose.Tests`. The WinForms UI itself requires Windows; it cannot run on macOS.

## .NET MAUI UI

Install the [.NET 10 MAUI workload](https://learn.microsoft.com/dotnet/maui/get-started/installation) (`dotnet workload install maui`) and the platform SDKs for your target. Open `GildedRose.Maui/GildedRose.Maui.csproj` in Visual Studio or run with a target framework, for example on a configured Mac:

```sh
dotnet build GildedRose.Maui -f net10.0-maccatalyst
dotnet run --project GildedRose.Maui -f net10.0-maccatalyst
```

The MAUI app targets Android, iOS, Mac Catalyst, and Windows (the Windows target is included when building on Windows). It offers the same add/edit/remove, save, date selection, and advance-day workflow. Its SQLite file is stored in the platform's `FileSystem.AppDataDirectory` (`inventory.db`). The WinForms and MAUI apps use **separate local databases** by default; they do not sync automatically. The MAUI app has not been compiled or run in this workspace because the MAUI workload is not installed and installing it requires elevated permissions.
