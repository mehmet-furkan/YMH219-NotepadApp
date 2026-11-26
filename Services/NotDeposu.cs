using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Bellekteki not koleksiyonunu (List&lt;Not&gt;) yönetir:
/// ekleme, güncelleme, silme ve arama. Her değişiklikten sonra
/// dosya servisi aracılığıyla otomatik kaydeder.
/// </summary>
public class NotDeposu
{
    private readonly List<Not> _notlar = new();
    private readonly NotDosyaServisi _dosyaServisi;

    public NotDeposu(NotDosyaServisi dosyaServisi)
    {
        _dosyaServisi = dosyaServisi;
    }

    public int Sayi => _notlar.Count;

    /// <summary>Notları dosyadan yükler, öncekileri temizler.</summary>
    public void Yukle()
    {
        var yuklenen = _dosyaServisi.Yukle();
        _notlar.Clear();
        _notlar.AddRange(yuklenen);
    }

    public void Kaydet() => _dosyaServisi.Kaydet(_notlar);

    public Not Ekle(string baslik, string icerik, string kategori)
    {
        Dogrula(baslik);
        var not = new Not(baslik.Trim(), icerik, kategori);
        _notlar.Add(not);
        Kaydet();
        return not;
    }

    public void Guncelle(Not not, string baslik, string icerik, string kategori)
    {
        Dogrula(baslik);
        not.Guncelle(baslik.Trim(), icerik, kategori);
        Kaydet();
    }

    public void Sil(Not not)
    {
        if (_notlar.Remove(not))
            Kaydet();
    }

    /// <summary>Aranan metni içeren notları en son düzenlenen üstte olacak şekilde döner.</summary>
    public List<Not> Ara(string aranan)
    {
        return _notlar
            .Where(n => n.Iceriyor(aranan))
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    private static void Dogrula(string baslik)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Not başlığı boş olamaz.");
    }
}
