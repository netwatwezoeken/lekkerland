# Gilded Rose daily inventory

Windows Forms application for tracking Gilded Rose inventory, with an independent SQLite snapshot for every date.

## Architecture

```
                  +----------------------+
                  |      WinForms        |
                  +----------------------+
                    |                  |
       inventory    |                  | read/write
         logic      v                  v  snapshots
            +------------+       +----------------+
            |    Core    |       |   SQLite DB    |
            | GildedRose |       |  inventory.db  |
            +------------+       +----------------+
```

WinForms uses Core for inventory logic and accesses SQLite directly for daily inventory snapshots.

## Run on Windows

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then from this directory run:

```
dotnet run --project GildedRoseKata.WinForms
```

Run the tests

```
dotnet test
```

See `GildedRoseRequirements.md` for requirements.
