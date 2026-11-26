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
        _depo.Yukle();
        ListeyiYenile();
        DurumGoster($"{_depo.Sayi} not yüklendi.");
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
        if (lstNotlar.SelectedItem is Not not && not != _seciliNot)
            NotuGoster(not);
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

    // ---------- Butonlar / menü (sonraki adımda dolduruluyor) ----------

    private void btnYeni_Click(object? sender, EventArgs e) => YeniNotHazirla();
    private void btnKaydet_Click(object? sender, EventArgs e) { }
    private void btnSil_Click(object? sender, EventArgs e) { }
    private void btnDisaAktar_Click(object? sender, EventArgs e) { }
    private void menuYenidenYukle_Click(object? sender, EventArgs e) => NotlariDosyadanYukle();
    private void menuCikis_Click(object? sender, EventArgs e) => Close();
    private void menuHakkinda_Click(object? sender, EventArgs e) { }
    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e) { }
}
