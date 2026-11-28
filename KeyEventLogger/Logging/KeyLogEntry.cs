namespace KeyEventLogger.Logging;

/// <summary>
/// Yakalanan klavye olayinin turleri tanimlandi.
/// </summary>
public enum KeyEventKind
{
    KeyDown,
    KeyUp
}

/// <summary>
/// Tek bir klavye olayina ait kayit bilgileri bu sinifta tutuldu.
/// </summary>
public class KeyLogEntry
{
    public DateTime Time { get; }
    public KeyEventKind Kind { get; }
    public string KeyName { get; }
    public int KeyCode { get; }
    public string Modifiers { get; }

    public KeyLogEntry(DateTime time, KeyEventKind kind, string keyName, int keyCode, string modifiers)
    {
        Time = time;
        Kind = kind;
        KeyName = keyName;
        KeyCode = keyCode;
        Modifiers = modifiers;
    }

    /// <summary>
    /// Olay turu arayuzde gosterilecek Turkce metne cevrildi.
    /// </summary>
    public string KindText => Kind switch
    {
        KeyEventKind.KeyDown => "Basıldı",
        KeyEventKind.KeyUp => "Bırakıldı",
        _ => Kind.ToString()
    };

    /// <summary>
    /// Kayit, dosyaya yazilacak tek satirlik formata donusturuldu.
    /// </summary>
    public string ToLogLine()
    {
        string modifiers = string.IsNullOrEmpty(Modifiers) ? "-" : Modifiers;
        return $"{Time:yyyy-MM-dd HH:mm:ss.fff} | {Kind,-8} | {KeyName,-15} | Kod: {KeyCode,3} | Değiştirici: {modifiers}";
    }
}
