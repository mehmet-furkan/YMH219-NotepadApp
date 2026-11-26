using System.Text;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Not listesinin JSON dosyasına serileştirilmesi, dosyadan okunması
/// ve tek bir notun .txt olarak dışa aktarılmasından sorumludur.
/// Form bu sınıfın içini bilmez; yalnızca Kaydet/Yukle/DisaAktar çağırır.
/// </summary>
public class NotDosyaServisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true // dosya insan tarafından da okunabilsin
    };

    public string DosyaYolu { get; }

    public NotDosyaServisi(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
    }

    /// <summary>Varsayılan konum: %AppData%\YMH219-NotepadApp\notlar.json</summary>
    public static string VarsayilanDosyaYolu()
    {
        var klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp");
        return Path.Combine(klasor, "notlar.json");
    }

    /// <summary>Not listesini JSON olarak dosyaya yazar.</summary>
    public void Kaydet(List<Not> notlar)
    {
        var klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        string json = JsonSerializer.Serialize(notlar, JsonAyarlari);

        // Önce geçici dosyaya yaz, sonra yer değiştir: yazma yarıda kesilirse
        // eski dosya bozulmamış olarak kalır.
        string geciciDosya = DosyaYolu + ".tmp";
        File.WriteAllText(geciciDosya, json, Encoding.UTF8);
        File.Move(geciciDosya, DosyaYolu, overwrite: true);
    }

    /// <summary>
    /// JSON dosyasından not listesini okur.
    /// Dosya yoksa boş liste döner; dosya bozuksa NotDosyasiBozukException fırlatır.
    /// </summary>
    public List<Not> Yukle()
    {
        if (!File.Exists(DosyaYolu))
            return new List<Not>();

        string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Not>();

        try
        {
            return JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari) ?? new List<Not>();
        }
        catch (JsonException ex)
        {
            throw new NotDosyasiBozukException(DosyaYolu, ex);
        }
    }

    /// <summary>
    /// Bozuk dosyayı silmeden yanına yedekler (notlar.json.bozuk-tarih),
    /// böylece kullanıcı verisi tamamen kaybolmaz.
    /// </summary>
    public string BozukDosyayiYedekle()
    {
        string yedek = $"{DosyaYolu}.bozuk-{DateTime.Now:yyyyMMdd-HHmmss}";
        File.Move(DosyaYolu, yedek);
        return yedek;
    }

    /// <summary>Tek bir notu düz metin dosyasına yazar.</summary>
    public static void DisaAktar(Not not, string hedefYol)
    {
        File.WriteAllText(hedefYol, not.DuzMetneCevir(), Encoding.UTF8);
    }
}

/// <summary>Not dosyası okunabilir JSON değilse fırlatılır.</summary>
public class NotDosyasiBozukException : Exception
{
    public string DosyaYolu { get; }

    public NotDosyasiBozukException(string dosyaYolu, Exception ic)
        : base($"Not dosyası okunamadı, içerik bozuk olabilir: {dosyaYolu}", ic)
    {
        DosyaYolu = dosyaYolu;
    }
}
