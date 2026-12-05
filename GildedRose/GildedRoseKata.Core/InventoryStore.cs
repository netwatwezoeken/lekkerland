using Microsoft.Data.Sqlite;

namespace GildedRoseKata.Core;

public sealed class InventoryStore
{
    private readonly string _connectionString;

    public InventoryStore(string databasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
        string fullPath = Path.GetFullPath(databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        _connectionString = new SqliteConnectionStringBuilder { DataSource = fullPath }.ToString();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS days (
                day TEXT PRIMARY KEY
            );
            CREATE TABLE IF NOT EXISTS inventory (
                day TEXT NOT NULL REFERENCES days(day) ON DELETE CASCADE,
                position INTEGER NOT NULL,
                name TEXT NOT NULL,
                sell_in INTEGER NOT NULL,
                quality INTEGER NOT NULL,
                PRIMARY KEY (day, position)
            );
            """;
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<DateOnly> ListDays()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT day FROM days ORDER BY day";
        using var reader = command.ExecuteReader();
        var days = new List<DateOnly>();
        while (reader.Read()) days.Add(DateOnly.ParseExact(reader.GetString(0), "yyyy-MM-dd"));
        return days;
    }

    public DailyInventory? Load(DateOnly day)
    {
        using var connection = Open();
        using var exists = connection.CreateCommand();
        exists.CommandText = "SELECT COUNT(*) FROM days WHERE day = $day";
        exists.Parameters.AddWithValue("$day", Key(day));
        if ((long)exists.ExecuteScalar()! == 0) return null;

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT name, sell_in, quality FROM inventory WHERE day = $day ORDER BY position";
        command.Parameters.AddWithValue("$day", Key(day));
        using var reader = command.ExecuteReader();
        var items = new List<InventoryItem>();
        while (reader.Read()) items.Add(new InventoryItem{
            Name = reader.GetString(0),
            SellIn = reader.GetInt32(1), 
            Quality = reader.GetInt32(2)
            
        });
        return new DailyInventory(day, items);
    }

    public void Save(DateOnly day, IEnumerable<InventoryItem> items)
    {
        var snapshot = items.ToList();
        ValidateItems(snapshot);

        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT OR IGNORE INTO days(day) VALUES ($day)";
        command.Parameters.AddWithValue("$day", Key(day));
        command.ExecuteNonQuery();
        command.CommandText = "DELETE FROM inventory WHERE day = $day";
        command.ExecuteNonQuery();
        InsertItems(connection, transaction, day, snapshot);
        transaction.Commit();
    }

    public void Reset(DateOnly day, IEnumerable<InventoryItem> items)
    {
        var snapshot = items.ToList();
        ValidateItems(snapshot);

        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM days";
            command.ExecuteNonQuery();
            command.CommandText = "INSERT INTO days(day) VALUES ($day)";
            command.Parameters.AddWithValue("$day", Key(day));
            command.ExecuteNonQuery();
        }
        InsertItems(connection, transaction, day, snapshot);
        transaction.Commit();
    }

    public DailyInventory AdvanceDay(DateOnly sourceDay)
    {
        var source = Load(sourceDay) ?? throw new InvalidOperationException("Save the current day before advancing.");
        var nextDay = sourceDay.AddDays(1);
        if (Load(nextDay) is not null) throw new InvalidOperationException("The next day already exists. Select it from the date picker instead.");
        var allItems = source.Items.ToList();
        var gildedRose = new GildedRose(allItems);
        gildedRose.UpdateQuality();
        Save(nextDay, allItems);
        return new DailyInventory(nextDay, allItems);
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON";
        pragma.ExecuteNonQuery();
        return connection;
    }

    private static void ValidateItems(IEnumerable<InventoryItem> items)
    {
        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Name)) throw new ArgumentException("Every item needs a name.", nameof(items));
            if (item.Quality < 0 || item.Quality > (item.Name == "Sulfuras, Hand of Ragnaros" ? 80 : 50))
                throw new ArgumentException("Quality must be between 0 and 50 (or 80 for Sulfuras).", nameof(items));
        }
    }

    private static void InsertItems(SqliteConnection connection, SqliteTransaction transaction, DateOnly day, IReadOnlyList<InventoryItem> items)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO inventory(day, position, name, sell_in, quality) VALUES ($day, $position, $name, $sellIn, $quality)";
        command.Parameters.AddWithValue("$day", Key(day));
        command.Parameters.Add("$position", SqliteType.Integer);
        command.Parameters.Add("$name", SqliteType.Text);
        command.Parameters.Add("$sellIn", SqliteType.Integer);
        command.Parameters.Add("$quality", SqliteType.Integer);
        for (int i = 0; i < items.Count; i++)
        {
            command.Parameters["$position"].Value = i;
            command.Parameters["$name"].Value = items[i].Name;
            command.Parameters["$sellIn"].Value = items[i].SellIn;
            command.Parameters["$quality"].Value = items[i].Quality;
            command.ExecuteNonQuery();
        }
    }

    private static string Key(DateOnly day) => day.ToString("yyyy-MM-dd");
}
