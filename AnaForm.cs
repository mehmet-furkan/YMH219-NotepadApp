using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp;

/// <summary>
/// Ana pencere: solda not listesi ve arama, sağda seçili notun düzenleme alanı.
/// İş mantığı NotDeposu'nda; form yalnızca kullanıcı olaylarını karşılar.
/// </summary>
public partial class AnaForm : Form
{
    private readonly NotDosyaServisi _dosyaServisi;
    private readonly NotDeposu _depo;

    // Şu an düzenlenen not; null ise kullanıcı yeni bir not yazıyordur.
    private Not? _seciliNot;

    // Kod tarafından alanlar doldurulurken TextChanged olaylarını yok saymak için.
    private bool _alanlarDolduruluyor;
    private bool _kaydedilmemisDegisiklikVar;

    public AnaForm()
    {
        InitializeComponent();
        _dosyaServisi = new NotDosyaServisi(NotDosyaServisi.VarsayilanDosyaYolu());
        _depo = new NotDeposu(_dosyaServisi);
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        lblDosyaYolu.Text = _dosyaServisi.DosyaYolu;
        NotlariDosyadanYukle();
        YeniNotHazirla();
    }

    private void NotlariDosyadanYukle()
    {
        try
        {
            _depo.Yukle();
            DurumGoster(_depo.Sayi == 0 ? "Kayıtlı not yok, yeni bir not ekleyin." : $"{_depo.Sayi} not yüklendi.");
        }
        catch (NotDosyasiBozukException ex)
        {
            // Bozuk dosyayı yedekleyip boş listeyle devam et; uygulama çökmesin.
            string yedek = _dosyaServisi.BozukDosyayiYedekle();
            _depo.Yukle();
            MessageBox.Show(
                $"{ex.Message}\n\nBozuk dosya şuraya yedeklendi:\n{yedek}\n\nBoş bir not listesiyle devam ediliyor.",
                "Not dosyası bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DurumGoster("Bozuk dosya yedeklendi, boş listeyle başlandı.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Not dosyası okunamadı:\n{ex.Message}", "Yükleme hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumGoster("Notlar yüklenemedi.");
        }
        ListeyiYenile();
    }

    // ---------- Liste ----------

    private void ListeyiYenile(Not? secilecek = null)
    {
        var notlar = _depo.Ara(txtArama.Text);

        lstNotlar.BeginUpdate();
        lstNotlar.Items.Clear();
        foreach (var not in notlar)
            lstNotlar.Items.Add(not);
        lstNotlar.EndUpdate();

        lblNotSayisi.Text = string.IsNullOrWhiteSpace(txtArama.Text)
            ? $"{_depo.Sayi} not"
            : $"{notlar.Count} / {_depo.Sayi} not gösteriliyor";

        if (secilecek != null && lstNotlar.Items.Contains(secilecek))
            lstNotlar.SelectedItem = secilecek;
    }

    private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstNotlar.SelectedItem is not Not not || not == _seciliNot) return;

        if (DegisiklikleriKorumakIcinSor())
        {
            NotuGoster(not);
            // Kaydetme listeyi yenilemiş olabilir; seçimi tıklanan nota sabitle.
            lstNotlar.SelectedItem = not;
        }
        else
        {
            // Kullanıcı vazgeçti: seçimi eski nota geri al.
            lstNotlar.SelectedIndexChanged -= lstNotlar_SelectedIndexChanged;
            if (_seciliNot != null) lstNotlar.SelectedItem = _seciliNot;
            else lstNotlar.ClearSelected();
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
        }
    }

    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        ListeyiYenile(_seciliNot);
    }

    // ---------- Düzenleme alanı ----------

    private void NotuGoster(Not not)
    {
        _seciliNot = not;
        _alanlarDolduruluyor = true;
        txtBaslik.Text = not.Baslik;
        cmbKategori.Text = not.Kategori;
        txtIcerik.Text = not.Icerik;
        _alanlarDolduruluyor = false;

        lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}   •   "
                      + $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        DegisiklikDurumu(false);
    }

    private void YeniNotHazirla()
    {
        _seciliNot = null;
        _alanlarDolduruluyor = true;
        txtBaslik.Clear();
        cmbKategori.Text = "Genel";
        txtIcerik.Clear();
        _alanlarDolduruluyor = false;

        lstNotlar.ClearSelected();
        lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
        DegisiklikDurumu(false);
        txtBaslik.Focus();
    }

    private void Duzenlendi(object? sender, EventArgs e)
    {
        if (!_alanlarDolduruluyor)
            DegisiklikDurumu(true);
    }

    private void DegisiklikDurumu(bool degisti)
    {
        _kaydedilmemisDegisiklikVar = degisti;
        Text = degisti ? "Not Defteri *" : "Not Defteri";
        btnSil.Enabled = _seciliNot != null;
        btnDisaAktar.Enabled = _seciliNot != null;
    }

    private void DurumGoster(string mesaj)
    {
        lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
    }

    // ---------- Ekle / Düzenle / Sil ----------

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        if (DegisiklikleriKorumakIcinSor())
            YeniNotHazirla();
    }

    private void btnKaydet_Click(object? sender, EventArgs e) => NotuKaydet();

    /// <summary>Alanlardaki bilgiyi kaydeder. Başarılıysa true döner.</summary>
    private bool NotuKaydet()
    {
        try
        {
            if (_seciliNot == null)
            {
                _seciliNot = _depo.Ekle(txtBaslik.Text, txtIcerik.Text, cmbKategori.Text);
                DurumGoster($"\"{_seciliNot.Baslik}\" eklendi.");
            }
            else
            {
                _depo.Guncelle(_seciliNot, txtBaslik.Text, txtIcerik.Text, cmbKategori.Text);
                DurumGoster($"\"{_seciliNot.Baslik}\" güncellendi.");
            }

            ListeyiYenile(_seciliNot);
            NotuGoster(_seciliNot);
            return true;
        }
        catch (ArgumentException ex)
        {
            // Kullanıcı hatası (boş başlık gibi): uyar ve alana odaklan.
            MessageBox.Show(ex.Message, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Not dosyaya yazılamadı:\n{ex.Message}", "Kayıt hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliNot == null) return;

        var cevap = MessageBox.Show($"\"{_seciliNot.Baslik}\" notu silinsin mi?", "Notu sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes) return;

        try
        {
            string baslik = _seciliNot.Baslik;
            _depo.Sil(_seciliNot);
            ListeyiYenile();
            YeniNotHazirla();
            DurumGoster($"\"{baslik}\" silindi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Silme işlemi kaydedilemedi:\n{ex.Message}", "Kayıt hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Kaydedilmemiş değişiklik varsa kullanıcıya sorar.
    /// Devam edilebilecekse true, işlem iptal edilmeliyse false döner.
    /// </summary>
    private bool DegisiklikleriKorumakIcinSor()
    {
        if (!_kaydedilmemisDegisiklikVar) return true;

        var cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?", "Not Defteri",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return cevap switch
        {
            DialogResult.Yes => NotuKaydet(),
            DialogResult.No => true,
            _ => false
        };
    }

    // ---------- Diğer ----------

    private void btnDisaAktar_Click(object? sender, EventArgs e)
    {
        if (_seciliNot == null)
        {
            MessageBox.Show("Dışa aktarmak için önce listeden bir not seçin.", "Not seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Ekranda kaydedilmemiş hâli varsa önce kaydet ki dosyaya güncel içerik yazılsın.
        if (_kaydedilmemisDegisiklikVar && !NotuKaydet()) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Notu düz metin olarak dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = GecerliDosyaAdi(_seciliNot.Baslik) + ".txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            NotDosyaServisi.DisaAktar(_seciliNot, dialog.FileName);
            DurumGoster($"Dışa aktarıldı: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Dışa aktarma hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Başlıktaki dosya adında kullanılamayan karakterleri temizler.</summary>
    private static string GecerliDosyaAdi(string baslik)
    {
        var gecersiz = Path.GetInvalidFileNameChars();
        var temiz = new string(baslik.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrEmpty(temiz) ? "not" : temiz;
    }

    private void menuYenidenYukle_Click(object? sender, EventArgs e)
    {
        if (DegisiklikleriKorumakIcinSor())
        {
            NotlariDosyadanYukle();
            YeniNotHazirla();
        }
    }

    private void menuCikis_Click(object? sender, EventArgs e) => Close();

    private void menuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Not Defteri — YMH219 Nesne Tabanlı Programlama ek ödevi\n\n" +
            "Notlar JSON olarak serileştirilip şu dosyada saklanır:\n" + _dosyaServisi.DosyaYolu +
            "\n\nMehmet Furkan Akyar — 240541056",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!DegisiklikleriKorumakIcinSor())
            e.Cancel = true;
    }
}
