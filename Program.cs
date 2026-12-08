using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace CountdownWidget;

internal sealed class Preferences
{
    public DateTime Target { get; set; } = DateTime.Now.AddDays(1);
    public bool Configured { get; set; }
    public bool ShowName { get; set; }
    public string EventName { get; set; } = "";
    public bool Use12Hour { get; set; }
    public int X { get; set; } = 100;
    public int Y { get; set; } = 100;
}

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Widget());
    }
}

internal sealed class Widget : Form
{
    private readonly string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopCountdownWidget", "portable-settings.json");
    private Preferences settings = new();
    private readonly Label[] numbers = new Label[4];
    private readonly Panel[] tiles = new Panel[4];
    private readonly Label title = new();
    private readonly Button gear = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 250 };
    private Point? dragMouse;
    private Point dragWindow;
    private static readonly Color BackgroundColor = Color.FromArgb(15, 23, 42);
    private static readonly Color TileColor = Color.FromArgb(30, 41, 59);
    private static readonly Color TextColor = Color.FromArgb(241, 245, 249);
    private static readonly Color MutedColor = Color.FromArgb(148, 163, 184);

    public Widget()
    {
        try
        {
            if (File.Exists(configPath)) settings = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(configPath)) ?? new();
        }
        catch { settings = new(); }
        Text = "Desktop Countdown";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(settings.X, settings.Y);
        Size = new Size(372, 76);
        BackColor = BackgroundColor;
        ShowInTaskbar = false;
        TopMost = false;
        title.ForeColor = TextColor;
        title.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        title.TextAlign = ContentAlignment.MiddleCenter;
        title.SetBounds(10, 3, 350, 22);
        Controls.Add(title);
        AttachDrag(this);
        AttachDrag(title);
        string[] labels = { "DAYS", "HRS", "MIN", "SEC" };
        for (int i = 0; i < 4; i++)
        {
            var tile = new Panel { BackColor = TileColor };
            tile.SetBounds(8 + i * 84, 10, 78, 54);
            var number = new Label
            {
                Text = "00", ForeColor = TextColor, Font = new Font("Segoe UI", 21, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            number.SetBounds(0, 0, 78, 37);
            var unit = new Label
            {
                Text = labels[i], ForeColor = MutedColor, Font = new Font("Segoe UI", 7),
                TextAlign = ContentAlignment.MiddleCenter
            };
            unit.SetBounds(0, 37, 78, 15);
            tile.Controls.Add(number);
            tile.Controls.Add(unit);
            Controls.Add(tile);
            tiles[i] = tile;
            numbers[i] = number;
            AttachDrag(tile);
            AttachDrag(number);
            AttachDrag(unit);
        }
        gear.Text = "⚙";
        gear.ForeColor = MutedColor;
        gear.BackColor = BackgroundColor;
        gear.FlatStyle = FlatStyle.Flat;
        gear.FlatAppearance.BorderSize = 0;
        gear.SetBounds(345, 21, 25, 30);
        gear.Click += (_, _) => ShowSettings();
        Controls.Add(gear);
        var menu = new ContextMenuStrip();
        menu.Items.Add("Settings...", null, (_, _) => ShowSettings());
        menu.Items.Add("Exit", null, (_, _) => Close());
        ContextMenuStrip = menu;
        foreach (Control tile in tiles) tile.ContextMenuStrip = menu;
        title.ContextMenuStrip = menu;
        timer.Tick += (_, _) => UpdateCountdown();
        timer.Start();
        FormClosing += (_, _) => Save();
        Shown += (_, _) => { if (!settings.Configured) BeginInvoke(ShowSettings); };
        ApplyLayout();
        UpdateCountdown();
    }

    private void AttachDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                dragMouse = Cursor.Position;
                dragWindow = Location;
            }
        };
        control.MouseMove += (_, e) =>
        {
            if (dragMouse.HasValue && Control.MouseButtons == MouseButtons.Left)
            {
                var delta = new Size(Cursor.Position.X - dragMouse.Value.X, Cursor.Position.Y - dragMouse.Value.Y);
                Location = dragWindow + delta;
            }
        };
        control.MouseUp += (_, _) =>
        {
            if (dragMouse.HasValue) { dragMouse = null; Save(); }
        };
    }

    private void Save()
    {
        settings.X = Left;
        settings.Y = Top;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(configPath)!);
            File.WriteAllText(configPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private void ApplyLayout()
    {
        bool visible = settings.ShowName && !string.IsNullOrWhiteSpace(settings.EventName);
        title.Visible = visible;
        title.Text = settings.EventName;
        int offset = visible ? 20 : 0;
        Height = 76 + offset;
        for (int i = 0; i < tiles.Length; i++) tiles[i].Top = 10 + offset;
        gear.Top = 21 + offset;
    }

    private void UpdateCountdown()
    {
        TimeSpan remaining = settings.Target - DateTime.Now;
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
        string[] values = { ((int)remaining.TotalDays).ToString("00"), remaining.Hours.ToString("00"), remaining.Minutes.ToString("00"), remaining.Seconds.ToString("00") };
        for (int i = 0; i < 4; i++) numbers[i].Text = values[i];
    }

    private void ShowSettings()
    {
        using var dialog = new Form
        {
            Text = "Countdown settings", Size = new Size(352, 320),
            StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, BackColor = BackgroundColor, ForeColor = TextColor,
            TopMost = true
        };
        var dateLabel = new Label { Text = "Date and time", Location = new Point(18, 14), AutoSize = true };
        var date = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom, Value = settings.Target,
            Location = new Point(18, 38), Width = 294
        };
        var formatLabel = new Label { Text = "Time format", Location = new Point(18, 77), AutoSize = true };
        var twelve = new RadioButton { Text = "12-hour (AM/PM)", Location = new Point(18, 101), Width = 155, Checked = settings.Use12Hour };
        var twentyFour = new RadioButton { Text = "24-hour", Location = new Point(182, 101), Width = 130, Checked = !settings.Use12Hour };
        void RefreshFormat() => date.CustomFormat = twelve.Checked ? "MMM dd, yyyy  hh:mm tt" : "MMM dd, yyyy  HH:mm";
        twelve.CheckedChanged += (_, _) => RefreshFormat();
        twentyFour.CheckedChanged += (_, _) => RefreshFormat();
        RefreshFormat();
        var showName = new CheckBox { Text = "Show event name", Location = new Point(18, 141), Width = 240, Checked = settings.ShowName };
        var nameLabel = new Label { Text = "Event name", Location = new Point(18, 174), AutoSize = true };
        var nameInput = new TextBox { Location = new Point(18, 195), Width = 294, Text = settings.EventName, Enabled = settings.ShowName };
        showName.CheckedChanged += (_, _) => nameInput.Enabled = showName.Checked;
        var saveButton = new Button
        {
            Text = "Save countdown", Location = new Point(18, 232), Size = new Size(294, 32),
            BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
        };
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.Click += (_, _) =>
        {
            settings.Target = date.Value;
            settings.Configured = true;
            settings.Use12Hour = twelve.Checked;
            settings.ShowName = showName.Checked;
            settings.EventName = nameInput.Text;
            Save();
            ApplyLayout();
            UpdateCountdown();
            dialog.DialogResult = DialogResult.OK;
            dialog.Close();
        };
        var exitButton = new Button
        {
            Text = "Close application", Location = new Point(18, 269), Size = new Size(294, 32),
            BackColor = TileColor, ForeColor = TextColor, FlatStyle = FlatStyle.Flat
        };
        exitButton.FlatAppearance.BorderSize = 0;
        exitButton.Click += (_, _) =>
        {
            var result = MessageBox.Show(dialog, "Close Desktop Countdown completely? The countdown will stop until you launch it again.",
                "Close application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                dialog.Close();
                Close();
            }
        };
        dialog.ClientSize = new Size(334, 317);
        dialog.Controls.AddRange(new Control[] { dateLabel, date, formatLabel, twelve, twentyFour, showName, nameLabel, nameInput, saveButton, exitButton });
        dialog.ShowDialog(this);
    }
}
