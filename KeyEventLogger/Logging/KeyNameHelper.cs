namespace KeyEventLogger.Logging;

/// <summary>
/// Tus kodlarinin daha anlasilir isimlerle gosterilmesi icin yardimci sinif olusturuldu.
/// </summary>
public static class KeyNameHelper
{
    private static readonly Dictionary<Keys, string> SpecialNames = new()
    {
        [Keys.Space] = "Boşluk",
        [Keys.Enter] = "Enter",
        [Keys.Back] = "Backspace",
        [Keys.Tab] = "Tab",
        [Keys.Escape] = "Esc",
        [Keys.ShiftKey] = "Shift",
        [Keys.ControlKey] = "Ctrl",
        [Keys.Menu] = "Alt",
        [Keys.Capital] = "CapsLock",
        [Keys.Up] = "Yukarı Ok",
        [Keys.Down] = "Aşağı Ok",
        [Keys.Left] = "Sol Ok",
        [Keys.Right] = "Sağ Ok",
        [Keys.Delete] = "Delete",
        [Keys.Insert] = "Insert",
        [Keys.Home] = "Home",
        [Keys.End] = "End",
        [Keys.PageUp] = "PageUp",
        [Keys.PageDown] = "PageDown",
        [Keys.LWin] = "Sol Windows",
        [Keys.RWin] = "Sağ Windows",
        [Keys.OemPeriod] = "Nokta",
        [Keys.Oemcomma] = "Virgül",
        [Keys.OemMinus] = "Eksi",
        [Keys.Oemplus] = "Artı"
    };

    /// <summary>
    /// Tus kodu icin gosterilecek isim belirlendi.
    /// </summary>
    public static string GetDisplayName(Keys keyCode)
    {
        if (SpecialNames.TryGetValue(keyCode, out string? name))
        {
            return name;
        }

        // Ust siradaki rakam tuslari D0-D9 yerine sade rakam olarak gosterildi.
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
        {
            return ((int)(keyCode - Keys.D0)).ToString();
        }

        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
        {
            return "Num " + (int)(keyCode - Keys.NumPad0);
        }

        return keyCode.ToString();
    }
}
