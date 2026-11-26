# YMH219-NotepadApp — Not Defteri

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması.
Notlar **JSON serileştirme** ile bir dosyaya yazılır ve uygulama her açıldığında otomatik olarak geri yüklenir.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi (Dosya İşlemleri + Serileştirme)

## Ekran Görüntüleri

**Ana ekran:** solda not listesi, sağda seçili notun başlığı, kategorisi, tarihleri ve içeriği.

![Ana ekran](docs/ana-ekran.png)

**Arama:** başlık, içerik veya kategoriye göre anlık filtreleme.

![Arama](docs/arama.png)

**Hata yönetimi:** not dosyası bozuksa uygulama çökmez; bozuk dosya yedeklenir ve kullanıcı bilgilendirilir.

![Bozuk dosya uyarısı](docs/bozuk-dosya-uyarisi.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- `System.Text.Json` — nesneleri JSON'a serileştirme / JSON'dan geri okuma
- `System.IO` — `File`, `Path`, `Directory` ile dosya işlemleri
- Harici NuGet paketi **kullanılmadı**.

## Kurulum ve Çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (ya da .NET masaüstü iş yükü kurulu Visual Studio 2022/2026).

**Visual Studio ile:** `YMH219-NotepadApp.slnx` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**

```bash
git clone https://github.com/mehmet-furkan/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet run
```

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notlar.json`

## Temel Özellikler

- Başlık, kategori ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**
- Notların JSON dosyasına **otomatik kaydı** (her ekleme, güncelleme ve silme işleminden sonra) ve açılışta **otomatik geri yükleme**
- Her not için **oluşturma** ve **son düzenleme** tarihi
- Seçili notu **düz metin (.txt) olarak dışa aktarma**
- Başlık, içerik veya kategoriye göre **arama ve filtreleme**
- Kaydedilmemiş değişiklik varsa başka nota geçerken, yeni not açarken ya da uygulamayı kapatırken **uyarı**
- Klavye kısayolları: `Ctrl+N` yeni not, `Ctrl+S` kaydet, `Ctrl+E` dışa aktar, `F5` dosyadan yeniden yükle

## Proje Yapısı

```
Models/
  Not.cs                 → Not sınıfı: veri + Guncelle(), Iceriyor(), DuzMetneCevir()
Services/
  NotDosyaServisi.cs     → JSON kaydet/yükle, .txt dışa aktar, bozuk dosya yedekleme
  NotDeposu.cs           → List<Not> yönetimi: Ekle / Guncelle / Sil / Ara + otomatik kayıt
AnaForm.cs               → Arayüz olayları (form iş mantığı içermez, depoyu çağırır)
AnaForm.Designer.cs      → Form tasarımı
```

Katmanlar birbirinden ayrıdır: **Form → NotDeposu → NotDosyaServisi**.
Form dosya biçimini bilmez; JSON yerine XML kullanılmak istense yalnızca `NotDosyaServisi` değişir.

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Not dosyası yok (ilk açılış) | Boş listeyle başlanır, dosya ilk kayıtta oluşturulur |
| Not dosyası bozuk (geçersiz JSON) | `NotDosyasiBozukException` yakalanır, dosya `notlar.json.bozuk-<tarih>` olarak yedeklenir, kullanıcı bilgilendirilir |
| Dosyaya yazılamıyor (izin / disk) | `IOException` / `UnauthorizedAccessException` yakalanır, hata mesajı gösterilir |
| Başlık boş | Kayıt yapılmaz, kullanıcı uyarılır |
| Kayıt sırasında yazma yarıda kalırsa | Önce `.tmp` dosyasına yazılıp sonra yer değiştirildiği için eski dosya bozulmaz |

## Bilinen Sınırlamalar / Geliştirme Notları

- İçerik düz metin olarak saklanır; RichTextBox biçimlendirmesi (kalın, renk vb.) kaydedilmez.
- Tek bir not dosyası kullanılır; farklı not dosyaları açma ("Farklı Aç") özelliği yoktur.
- Olası geliştirmeler: biçimlendirilmiş metin (RTF) desteği, kategoriye göre gruplama, notları sabitleme.

## Öğrenci

**Mehmet Furkan Akyar** — 240541056
