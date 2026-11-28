using System.Text;

namespace KeyEventLogger.Logging;

/// <summary>
/// Kayitlarin yerel bir metin dosyasina yazilmasi bu sinifa ayrildi.
/// </summary>
public class LogFileWriter
{
    /// <summary>
    /// Kayitlar StreamWriter ile UTF-8 formatinda dosyaya yazildi.
    /// </summary>
    public void Write(string filePath, IEnumerable<KeyLogEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);
        writer.WriteLine("YMH219 - Key Event Logger Kayıtları");
        writer.WriteLine($"Oluşturulma zamanı: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine(new string('-', 90));

        int count = 0;
        foreach (KeyLogEntry entry in entries)
        {
            writer.WriteLine(entry.ToLogLine());
            count++;
        }

        writer.WriteLine(new string('-', 90));
        writer.WriteLine($"Toplam kayıt: {count}");
    }
}
