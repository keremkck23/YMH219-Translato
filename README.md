# YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

**Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında geliştirilen, dış bir çeviri web servisine (API) asenkron olarak bağlanan çok dilli sözlük ve çeviri masaüstü uygulamasıdır.

Uygulama, arayüzü kilitlemeden (`async`/`await`) `HttpClient` üzerinden REST API çağrısı yapar, dönen JSON yanıtını `System.Text.Json` ile çözümler ve çeviri sonucunu sözlük alternatifleriyle birlikte kullanıcıya sunar.

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Teknoloji / Paket | Açıklama |
| --- | --- | --- |
| Programlama Dili | C# (.NET 10) | Modern C# özellikleri ve nullable referans türleri |
| Arayüz | Windows Forms (`net10.0-windows`) | Masaüstü grafik kullanıcı arayüzü |
| HTTP İstemcisi | `System.Net.Http.HttpClient` | Çeviri API'sine asenkron GET istekleri |
| JSON Çözümleme | `System.Text.Json` (`JsonDocument`, `JsonSerializer`) | API yanıtlarını çözümleme ve geçmişi kaydetme |
| Sesli Okuma (TTS) | `System.Speech` (`9.0.0` NuGet paketi) | Çevrilen metni asenkron olarak seslendirme |
| Çeviri API'si | **MyMemory Translation API** | Ücretsiz ve API anahtarı gerektirmeyen REST servisi |

### Tercih Edilen API Hakkında
Projede ücretsiz ve anahtar gerektirmeyen **MyMemory Translation API** (`https://api.mymemory.translated.net/get`) kullanılmıştır. Herhangi bir gizli API anahtarına ihtiyaç duyulmadığı için uygulama klonlandıktan sonra ek yapılandırma yapmadan doğrudan çalıştırılabilir.

---

## Uygulamanın Temel Özellikleri

### Asgari Gereksinimler
- **Çoklu Dil Seçimi:** 14 farklı dil arasında kaynak ve hedef dil seçimi (`ComboBox`).
- **Asenkron API Çağrısı:** `async`/`await` ile arayüz donmadan çeviri, yükleme göstergesi (`ProgressBar`) ve devam eden isteği iptal etme (`CancellationTokenSource`).
- **JSON Çözümleme:** `System.Text.Json` ile ana çeviri, eşleşme puanı ve alternatif çevirilerin ayrıştırılması.
- **Kapsüllenmiş Servis Katmanı:** Çeviri mantığı `ICeviriServisi` arayüzü ve `CeviriServisi` sınıfı içinde arayüzden tamamen ayrılmıştır.
- **Kapsamlı Hata Yönetimi:** Çevrimdışı (ağ) hatası, zaman aşımı, kota aşımı, geçersiz girdi ve JSON çözümleme hataları `CeviriServisHatasi` ile yakalanarak kullanıcıya anlaşılır mesajlarla bildirilir; uygulama kapanmaz.

### İsteğe Bağlı Geliştirmeler
- **Sözlük Alternatifleri:** API yanıtındaki `matches` dizisinden elde edilen alternatif çeviri önerileri listelenir ve çift tıklamayla hedef alana aktarılabilir.
- **Çeviri Geçmişi ve Arama:** Yapılan tüm çeviriler `%LocalAppData%\YMH219Translator\gecmis.json` dosyasında otomatik olarak saklanır, tabloda listelenir ve anlık filtrelenebilir.
- **Geçmişi Dosyaya Kaydetme:** Çeviri geçmişi `.txt` veya `.json` formatında dışa aktarılabilir.
- **Hızlı Dil Menüsü ve Dil Değiştirme (⇄):** Menü çubuğundaki *Hızlı Diller* altından tek tıkla popüler dil çiftleri seçilebilir veya kaynak/hedef diller anında yer değiştirilebilir.
- **Sesli Okutma (TTS):** `System.Speech` kullanılarak çevrilen metin hedef dile uygun sistem sesiyle okutulabilir ve istenildiğinde durdurulabilir.
- **Kısayol ve Pano Desteği:** `Ctrl+Enter` ile hızlı çeviri, tek tıkla yapıştır/kopyala/temizle butonları.

---

## Ekran Görüntüleri

### 1. Ana Ekran, Canlı Çeviri, Sözlük Alternatifleri ve Geçmiş
![Ana Ekran ve Canlı Çeviri](docs/screenshots/01-ana-ekran-ceviri.png)

### 2. Çevrimdışı / Ağ Hatası Yönetimi ve Geçmişte Arama
![Çevrimdışı Hata Yönetimi ve Geçmiş Filtreleme](docs/screenshots/02-hata-yonetimi-ve-arama.png)

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022/2026 `.NET Desktop Development` iş yükü)
- Aktif internet bağlantısı (canlı çeviri istekleri için)

### Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/keremkck23/YMH219-Translato.git
   cd YMH219-Translato
   ```
2. `YMH219-Translator.sln` çözüm dosyasını Visual Studio ile açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin ve **F5** (Başlat) tuşuna basın.

### Komut Satırı (.NET CLI) ile Çalıştırma
```bash
git clone https://github.com/keremkck23/YMH219-Translato.git
cd YMH219-Translato
dotnet restore YMH219-Translator.sln
dotnet run --project YMH219.Translator\YMH219.Translator.csproj
```

---

## Proje Dizin Yapısı

```text
YMH219-Translator.sln
├── .gitignore
├── README.md
├── docs/
│   └── screenshots/
└── YMH219.Translator/
    ├── YMH219.Translator.csproj
    ├── Program.cs                      # Uygulama giriş noktası ve bağımlılık enjeksiyonu (DI)
    ├── MainForm.cs                     # Arayüz olay yönetimi ve asenkron akış
    ├── MainForm.Designer.cs            # Windows Forms kontrol yerleşimi
    ├── Models/
    │   ├── DilSecenegi.cs              # Desteklenen dil modeli
    │   ├── CeviriIstegi.cs             # İstek parametreleri ve girdi doğrulama
    │   ├── CeviriSonucu.cs             # Çözümlenmiş çeviri yanıtı
    │   ├── AlternatifCeviri.cs         # Sözlük alternatif önerisi
    │   └── CeviriGecmisiKaydi.cs       # Geçmiş kaydı modeli
    ├── Exceptions/
    │   └── CeviriServisHatasi.cs       # Özel hata sınıfı ve hata türleri (enum)
    └── Services/
        ├── ICeviriServisi.cs           # Çeviri servisi arayüzü (soyutlama)
        ├── CeviriServisi.cs            # HttpClient + MyMemory API + System.Text.Json
        ├── DilKatalogu.cs              # Hazır dil listesi ve hızlı dil çiftleri
        ├── GecmisServisi.cs            # JSON kalıcılık, arama ve TXT/JSON dışa aktarım
        └── SesliOkumaServisi.cs        # System.Speech tabanlı sesli okuma servisi
```

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- **İnternet Bağlantısı:** Çeviri işlemleri dış REST API üzerinden yapıldığı için internet bağlantısı gerektirir. Çevrimdışı durumda uygulama çökmeden kullanıcıyı durum çubuğu ve uyarı penceresi ile bilgilendirir.
- **MyMemory Ücretsiz Kullanım Sınırı:** Anonim kullanımda tek istekte en fazla **500 karakter** ve günlük belirli bir kelime kotası uygulanır. Karakter sayacı arayüzde bu sınırı anlık olarak denetler.
- **Sesli Okuma Dilleri:** `System.Speech`, Windows'ta kurulu olan yerel ses paketlerini kullanır. Hedef dilin ses paketi sistemde kurulu değilse varsayılan sistem sesi ile okuma yapılır.

---

## Öğrenci Bilgileri

- **Adı Soyadı:** Kerem Küçük
- **Öğrenci Numarası:** *(Teslim öncesinde güncelleyiniz)*
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
