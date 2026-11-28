namespace KeyEventLogger.Logging;

/// <summary>
/// Kayit durumu, kayit listesi ve istatistik islemleri bu sinifta toplandi.
/// Sinif yalnizca formdan gelen olaylari isler; sistem genelinde dinleme yapilmamistir.
/// </summary>
public class KeyEventRecorder
{
    private readonly List<KeyLogEntry> _entries = new();
    private readonly Dictionary<string, int> _keyCounts = new();

    public bool IsRecording { get; private set; }
    public bool IncludeKeyUp { get; set; }
    public DateTime? StartedAt { get; private set; }
    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    /// <summary>
    /// Yeni kayit eklendiginde arayuzun bilgilendirilmesi icin olay tanimlandi.
    /// </summary>
    public event EventHandler<KeyLogEntry>? EntryAdded;

    /// <summary>
    /// Kayit durumu degistiginde arayuzun bilgilendirilmesi icin olay tanimlandi.
    /// </summary>
    public event EventHandler? RecordingStateChanged;

    /// <summary>
    /// Kayitlar temizlendiginde arayuzun bilgilendirilmesi icin olay tanimlandi.
    /// </summary>
    public event EventHandler? Cleared;

    /// <summary>
    /// Kayit islemi baslatildi.
    /// </summary>
    public void Start()
    {
        if (IsRecording)
        {
            return;
        }

        IsRecording = true;
        StartedAt = DateTime.Now;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Kayit islemi durduruldu.
    /// </summary>
    public void Stop()
    {
        if (!IsRecording)
        {
            return;
        }

        IsRecording = false;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Tum kayitlar ve istatistikler silindi.
    /// </summary>
    public void Clear()
    {
        _entries.Clear();
        _keyCounts.Clear();
        Cleared?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Formdan gelen klavye olayi kayit aktifse listeye eklendi.
    /// </summary>
    public void Record(KeyEventKind kind, Keys keyCode, Keys modifiers)
    {
        if (!IsRecording)
        {
            return;
        }

        if (kind == KeyEventKind.KeyUp && !IncludeKeyUp)
        {
            return;
        }

        string keyName = KeyNameHelper.GetDisplayName(keyCode);
        var entry = new KeyLogEntry(DateTime.Now, kind, keyName, (int)keyCode, FormatModifiers(modifiers, keyCode));
        _entries.Add(entry);

        // Istatistik yalnizca tusa basilma olaylari icin tutuldu.
        if (kind == KeyEventKind.KeyDown)
        {
            _keyCounts[keyName] = _keyCounts.TryGetValue(keyName, out int count) ? count + 1 : 1;
        }

        EntryAdded?.Invoke(this, entry);
    }

    /// <summary>
    /// Toplam tusa basilma sayisi hesaplandi.
    /// </summary>
    public int TotalKeyDownCount => _keyCounts.Values.Sum();

    /// <summary>
    /// En sik kullanilan tuslar buyukten kucuge siralanarak donduruldu.
    /// </summary>
    public IEnumerable<KeyValuePair<string, int>> GetTopKeys(int count) =>
        _keyCounts.OrderByDescending(p => p.Value).ThenBy(p => p.Key).Take(count);

    /// <summary>
    /// Verilen saat araligindaki kayitlar filtrelendi.
    /// </summary>
    public IEnumerable<KeyLogEntry> Filter(TimeSpan from, TimeSpan to) =>
        _entries.Where(e => e.Time.TimeOfDay >= from && e.Time.TimeOfDay <= to);

    /// <summary>
    /// Ctrl, Shift ve Alt degistiricileri okunabilir metne cevrildi.
    /// </summary>
    private static string FormatModifiers(Keys modifiers, Keys keyCode)
    {
        var parts = new List<string>();

        if (modifiers.HasFlag(Keys.Control) && keyCode != Keys.ControlKey)
        {
            parts.Add("Ctrl");
        }
        if (modifiers.HasFlag(Keys.Shift) && keyCode != Keys.ShiftKey)
        {
            parts.Add("Shift");
        }
        if (modifiers.HasFlag(Keys.Alt) && keyCode != Keys.Menu)
        {
            parts.Add("Alt");
        }

        return string.Join("+", parts);
    }
}
