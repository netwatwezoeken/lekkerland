using System.ComponentModel;
using GildedRoseKata.Core;

namespace GildedRoseKata.WinForms;

public sealed class InventoryForm : Form
{
    private readonly InventoryStore _store;
    private readonly DateTimePicker _datePicker = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly BindingList<EditableItem> _items = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };
    private readonly Label _status = new() { AutoSize = true, Padding = new Padding(6) };
    private bool _dirty;
    private bool _loading;

    public InventoryForm(InventoryStore store, string databasePath)
    {
        _store = store;
        Text = "Gilded Rose — Daily Inventory";
        MinimumSize = new Size(640, 430);
        Size = new Size(850, 580);
        StartPosition = FormStartPosition.CenterScreen;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10), WrapContents = true };
        top.Controls.Add(new Label { Text = "Inventory date:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        top.Controls.Add(_datePicker);
        top.Controls.Add(Button("Save day", SaveDay));
        top.Controls.Add(Button("Advance day", AdvanceDay));
        top.Controls.Add(Button("Add item", AddItem));
        top.Controls.Add(Button("Remove selected", RemoveSelected));
        top.Controls.Add(Button("Reset", Reset));

        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Item name", DataPropertyName = nameof(EditableItem.Name), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 240 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sell in (days)", DataPropertyName = nameof(EditableItem.SellIn), Width = 125 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Quality", DataPropertyName = nameof(EditableItem.Quality), Width = 100 });
        _grid.DataSource = _items;
        _grid.CellValueChanged += (_, _) => MarkDirty();
        _grid.DataError += (_, e) => { e.ThrowException = false; ShowError("Sell in and quality must be whole numbers."); };

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(10, 4, 10, 4) };
        bottom.Controls.Add(_status);
        Controls.Add(_grid);
        Controls.Add(top);
        Controls.Add(bottom);
        FormClosing += (_, e) => { if (!ConfirmDiscard()) e.Cancel = true; };
        _datePicker.ValueChanged += (_, _) => LoadSelectedDay();

        var days = _store.ListDays();
        _datePicker.Value = days.Count > 0 ? days[^1].ToDateTime(TimeOnly.MinValue) : DateTime.Today;
        LoadSelectedDay();
        UpdateStatus(databasePath);
    }

    private void LoadSelectedDay()
    {
        if (_loading) return;
        if (!ConfirmDiscard())
        {
            _loading = true;
            _datePicker.Value = _shownDate.ToDateTime(TimeOnly.MinValue);
            _loading = false;
            return;
        }

        _shownDate = SelectedDay;
        _loading = true;
        _items.Clear();
        var saved = _store.Load(_shownDate);
        if (saved is not null)
            foreach (var item in saved.Items) _items.Add(new EditableItem(item.Name, item.SellIn, item.Quality));
        _loading = false;
        _dirty = false;
        _status.Text = saved is null ? "New day — add items, then save." : $"Saved day — {saved.Items.Count} items.";
    }

    private DateOnly _shownDate = DateOnly.FromDateTime(DateTime.Today);
    private DateOnly SelectedDay => DateOnly.FromDateTime(_datePicker.Value);

    private void SaveDay(object? sender, EventArgs e)
    {
        try
        {
            if (!_grid.EndEdit()) return;
            _store.Save(SelectedDay, _items.Select(item => new InventoryItem { Name = item.Name.Trim(), SellIn = item.SellIn, Quality = item.Quality}));
            _dirty = false;
            _status.Text = $"Saved {SelectedDay:yyyy-MM-dd} — {_items.Count} items.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ShowError(ex.Message);
        }
    }

    private void AdvanceDay(object? sender, EventArgs e)
    {
        if (_dirty)
        {
            ShowError("Save this day before advancing.");
            return;
        }
        try
        {
            var next = _store.AdvanceDay(SelectedDay);
            _datePicker.Value = next.Date.ToDateTime(TimeOnly.MinValue);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            ShowError(ex.Message);
        }
    }

    private void AddItem(object? sender, EventArgs e)
    {
        _items.Add(new EditableItem("New item", 10, 20));
        MarkDirty();
        _grid.CurrentCell = _grid.Rows[^1].Cells[0];
        _grid.BeginEdit(true);
    }

    private void RemoveSelected(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is EditableItem item)
        {
            _items.Remove(item);
            MarkDirty();
        }
    }

    private void Reset(object? sender, EventArgs e)
    {
        if (!ConfirmDiscard()) return;
        if (MessageBox.Show(this,
                "Reset the database and replace all saved days with the initial inventory?", "Reset inventory",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            _store.Reset(SelectedDay, InitialInventory.Create());
            _dirty = false;
            LoadSelectedDay();
            _status.Text = $"Database reset — {_items.Count} initial items on {SelectedDay:yyyy-MM-dd}.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ShowError(ex.Message);
        }
    }

    private bool ConfirmDiscard() => !_dirty || MessageBox.Show(this,
        "Discard unsaved changes to this day?", "Gilded Rose", MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning) == DialogResult.Yes;

    private void MarkDirty()
    {
        if (!_loading)
        {
            _dirty = true;
            _status.Text = "Unsaved changes";
        }
    }

    private void UpdateStatus(string path) => _status.Text += $"  Database: {path}";

    private void ShowError(string message) => MessageBox.Show(this, message, "Gilded Rose",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static Button Button(string text, EventHandler click)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += click;
        return button;
    }

    private sealed class EditableItem(string name, int sellIn, int quality)
    {
        public string Name { get; set; } = name;
        public int SellIn { get; set; } = sellIn;
        public int Quality { get; set; } = quality;
    }
}
