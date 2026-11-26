namespace NotepadApp.Models;

/// <summary>
/// Tek bir notu temsil eder. Başlık, içerik ve tarih bilgilerini tutar.
/// JSON serileştirme için public get/set özellikleri ve parametresiz kurucu bulunur.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public string Kategori { get; set; } = "Genel";
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    // JSON serileştirici nesneyi oluştururken bu kurucuyu kullanır.
    public Not() { }

    public Not(string baslik, string icerik, string kategori = "Genel")
    {
        Baslik = baslik;
        Icerik = icerik;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
    }

    /// <summary>Notun içeriğini değiştirir ve düzenleme tarihini günceller.</summary>
    public void Guncelle(string baslik, string icerik, string kategori)
    {
        Baslik = baslik;
        Icerik = icerik;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        DuzenlemeTarihi = DateTime.Now;
    }

    /// <summary>Notun başlığında, içeriğinde veya kategorisinde arama yapar.</summary>
    public bool Iceriyor(string aranan)
    {
        if (string.IsNullOrWhiteSpace(aranan)) return true;
        return Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
            || Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
    }

    /// <summary>Notu düz metin (.txt) biçimine çevirir.</summary>
    public string DuzMetneCevir()
    {
        return $"{Baslik}{Environment.NewLine}"
             + $"Kategori: {Kategori}{Environment.NewLine}"
             + $"Oluşturma: {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
             + $"Son düzenleme: {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
             + new string('-', 40) + Environment.NewLine
             + Icerik;
    }

    // ListBox bu metni gösterir.
    public override string ToString()
    {
        var baslik = string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız)" : Baslik;
        return $"{baslik}  [{Kategori}]";
    }
}
