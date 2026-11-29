# YMH219-KeyEventLogger

**Ad Soyad:** Mehmet Fatih Şık  
**Öğrenci No:** 220541021

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen eğitsel bir klavye olay kaydedicisidir. Uygulama, Windows Forms üzerinde `KeyDown` ve `KeyUp` olaylarının nasıl yakalandığını ve olay bilgilerinin uygulama içinde nasıl işlendiğini gösterir.

> **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı değildir. Tuş olayları yalnızca uygulamanın kendi penceresi odaktayken (`KeyPreview`) yakalanır. Global keyboard hook, gizli/arka plan çalışma, başlangıçta otomatik çalışma, parola yakalama, başka uygulamalardan veri toplama veya ağ üzerinden veri gönderme **bulunmamaktadır**.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (`ListView`, `ToolStrip`, `DateTimePicker`, `SaveFileDialog`)
- `StreamWriter` ile dosya işlemleri
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

```
KeyEventLogger/
  Program.cs               Uygulama giriş noktası
  MainForm.cs              Ana pencere, klavye olayları ve arayüz
  Logging/
    KeyLogEntry.cs         Tek bir tuş olayının kayıt modeli
    KeyEventRecorder.cs    Kayıt durumu, kayıt listesi, istatistik ve filtre
    KeyNameHelper.cs       Tuş kodlarının okunabilir isimlere çevrilmesi
    LogFileWriter.cs       Kayıtların .txt dosyasına yazılması
```

## Nesne Tabanlı Tasarım

- **Model sınıfı:** Her tuş olayı `KeyLogEntry` nesnesi olarak tutulur; dosya satırı biçimine dönüştürme de bu sınıfın sorumluluğundadır.
- **İş mantığının ayrılması:** Kayıt durumu, istatistik ve filtreleme `KeyEventRecorder` sınıfında; dosyaya yazma `LogFileWriter` sınıfında yapılır. Form yalnızca olayları bu sınıflara iletir.
- **Olaylar (event):** `KeyEventRecorder`, yeni kayıt ve durum değişikliklerini `EntryAdded`, `RecordingStateChanged` ve `Cleared` olaylarıyla arayüze bildirir.
- **Yardımcı sınıf:** Tuş kodlarının okunabilir isimlere çevrilmesi statik `KeyNameHelper` sınıfında toplanmıştır.

## Kurulum ve Çalıştırma

1. .NET 8 SDK veya Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) kurulu olmalıdır.
2. Depo klonlanır:
   ```
   git clone https://github.com/MehmetFatihSk/YMH219-KeyEventLogger.git
   ```
3. Visual Studio ile `YMH219-KeyEventLogger.sln` açılır ve `F5` ile çalıştırılır.
4. Komut satırından çalıştırmak için:
   ```
   cd YMH219-KeyEventLogger
   dotnet run --project KeyEventLogger
   ```

## Kullanım

1. **Başlat (F5)** ile kayıt başlatılır; üstteki gösterge yeşile döner.
2. Pencere aktifken basılan tuşlar zaman bilgisiyle listeye eklenir. Alttaki yazma alanı deneme amaçlı kullanılabilir.
3. **Durdur (F6)** ile kayıt durdurulur; gösterge kırmızıya döner.
4. **Temizle** ile ekrandaki kayıtlar onay alınarak silinir.
5. **Kaydet (.txt)** ile görünen kayıtlar seçilen bir metin dosyasına yazılır.
6. **KeyUp olaylarını da kaydet** seçeneği ile tuş bırakma olayları da listeye eklenir.

## Temel Özellikler

- Tuş adı, olay türü, tuş kodu, değiştirici tuşlar (Ctrl/Shift/Alt) ve milisaniye hassasiyetinde zaman bilgisi gösterilir.
- Başlat / Durdur / Temizle / Kaydet işlemleri bulunur.
- Kayıt durumu renkli bir gösterge ve durum çubuğu ile açıkça belirtilir.
- Toplam tuş basım sayısı ve en sık kullanılan 10 tuş listelenir (isteğe bağlı geliştirme).
- Kayıtlar saat aralığına göre filtrelenebilir (isteğe bağlı geliştirme).
- Dosya hataları uygulama kapanmadan kullanıcıya bildirilir.

### Örnek Kayıt Formatı

```
2026-11-28 20:38:01.429 | KeyDown  | A               | Kod:  65 | Değiştirici: -
2026-11-28 20:38:02.289 | KeyDown  | T               | Kod:  84 | Değiştirici: Shift
```

## Ekran Görüntüleri

| Başlangıç | Kayıt Aktif |
| --- | --- |
| ![Başlangıç ekranı](docs/screenshots/01-baslangic.png) | ![Kayıt aktif](docs/screenshots/02-kayit-aktif.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- `Tab` ve ok tuşları gibi bazı gezinme tuşları, odak bir buton üzerindeyken Windows Forms tarafından iletişim tuşu olarak işlendiği için yakalanmayabilir; bu nedenle odak varsayılan olarak yazma alanında tutulmuştur.
- Türkçe klavyeye özel bazı karakterler (`ğ`, `ş`, `ı` gibi) `Oem` tuş kodlarıyla gösterilebilir.
- Kayıtlar yalnızca kullanıcı **Kaydet** butonuna bastığında dosyaya yazılır; otomatik kayıt yapılmaz.
