# MODASTORE. — Dinamik E-Ticaret Web Uygulaması

**ModaStore**, **ASP.NET Core Razor Pages (.NET 9.0)**, **Entity Framework Core**, **MS SQL Server** ve **ASP.NET Core Identity** kullanılarak geliştirilmiş dinamik bir giyim e-ticaret web uygulamasıdır. Kırklareli Üniversitesi Pınarhisar MYO *İleri Web Programlama* dersi dönem sonu projesi kapsamında geliştirilmiştir.

---

## İçindekiler

- [Mimari ve Öne Çıkan Özellikler](#mimari-ve-öne-çıkan-özellikler)
- [Güvenlik ve Veri Bütünlüğü](#güvenlik-ve-veri-bütünlüğü)
- [Kullanılan Teknolojiler ve NuGet Paketleri](#kullanılan-teknolojiler-ve-nuget-paketleri)
- [Proje Klasör Yapısı ve Rotalar](#proje-klasör-yapısı-ve-rotalar)
- [Veritabanı Şeması ve İlişkiler](#veritabanı-şeması-ve-ilişkiler)
- [Başlangıç (Seed) Kataloğu ve Test Hesapları](#başlangıç-seed-kataloğu-ve-test-hesapları)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Geliştirici](#geliştirici)

---

## Mimari ve Öne Çıkan Özellikler

### Müşteri Akışı
- **Dinamik Anasayfa (`/Index`):** Veritabanından kategori kartları ve ürün sayıları, `OrderDetails` üzerinden `GroupBy` + `Sum` sorgusuyla hesaplanan **En Çok Satanlar (Top 4)** ve en güncel **Yeni Gelenler** listelenir.
- **Katalog, Arama, Filtreleme ve Sıralama (`/Products`):** Kategori filtresi, ad/açıklama araması ve fiyat/isim sıralaması tek bir `IQueryable` zincirinde birleştirilir.
- **Ürün Detay (`/Products/Details/{id}`):** Ürün görseli, beden seçenekleri, anlık stok durumu (`Kritik Stok` uyarısı dahil), toplam satış adedi ve aynı kategoriden benzer ürünler sunulur.
- **Canlı Senkron Session Sepet (`/Cart`):** `CartSessionHelper` üzerinden `ISession` içinde JSON olarak saklanır (`60` dakika zaman aşımı, `HttpOnly`, `IsEssential`). Sepete ekleme anında veritabanı stoğu düşülmez; sayfa açılışlarında ürün adı, fiyat, görsel ve stok limitleri veritabanından yeniden okunur (`HasStockIssues` kontrolü).
- **Üyelik ve Sipariş Akışı (`/Account/*`, `/Orders/Checkout`):** ASP.NET Core Identity ile kayıt, giriş, çıkış ve varsayılan adresin checkout ekranına otomatik taşınması.
- **Sipariş Geçmişi (`/Orders`, `/Orders/Details/{id}`):** Kullanıcı yalnızca kendi siparişlerini ve sipariş anında kilitlenmiş birim fiyat (`UnitPrice`) kayıtlarını görür.

### Yönetim Paneli (`/Admin`)
- **Özet Panel (`/Admin/Index`):** Toplam ürün, kategori, sipariş, kullanıcı sayısı ve kritik stok (`Stock <= 5`) sayacı.
- **Ürün Yönetimi (`/Admin/Products`):** Ekleme, düzenleme, listeleme ve silme; dosya boyutu (`5 MB`) ve uzantı (`.jpg`, `.jpeg`, `.png`, `.webp`) doğrulaması; özel görsellerin diskten temizlenmesi.
- **Kategori Yönetimi (`/Admin/Categories`):** Ekleme, düzenleme, listeleme ve silme; mükerrer ad engeli ve bağlı ürün varsa silme koruması (`TempData["ErrorMessage"]`).

---

## Güvenlik ve Veri Bütünlüğü

- **Merkezi Yetkilendirme:** `Program.cs` içinde `AdminOnly` politikası ve `AuthorizeFolder("/Admin", "AdminOnly")` klasör kilidi; sayfa sınıflarında ek olarak `[Authorize(Roles = "Admin")]`. Yetkisiz erişimler `/Account/AccessDenied` (`403`) ekranına yönlendirilir.
- **Identity Kuralları:** `RequireUniqueEmail = true`, en az `6` karakter şifre, küçük harf ve rakam zorunluluğu; yeni kayıtlara otomatik `User` rolü ataması.
- **Atomik Sipariş Transaction'ı:** `CheckoutModel.OnPostAsync` içinde `BeginTransactionAsync()` ile son stok/fiyat doğrulaması, `Order` ve `OrderDetail` kaydı, `UnitPrice` sabitleme, stok düşümü ve `ClearCart()` çalışır; hata/yetersiz stokta `RollbackAsync()`.
- **IDOR Koruması:** Sipariş detayı sorgusu `o.Id == id && o.UserId == userId` koşuluyla sınırlandırılmıştır.
- **Silme Kuralları (`DeleteBehavior`):**
  - `Category -> Product`: `Restrict` (ürünü olan kategori silinemez)
  - `Product -> OrderDetail`: `Restrict` (siparişi olan ürün silinemez)
  - `ApplicationUser -> Order`: `Restrict`
  - `Order -> OrderDetail`: `Cascade`

---

## Kullanılan Teknolojiler ve NuGet Paketleri

| Katman | Teknoloji / Paket | Sürüm / Detay | Görevi |
| :--- | :--- | :--- | :--- |
| **Çatı** | ASP.NET Core Razor Pages | `.NET 9.0` (`net9.0`) | Sunucu tarafı sayfa mimarisi |
| **Veritabanı** | MS SQL Server | `ModaStoreDb` | İlişkisel veri depolama |
| **ORM** | `Microsoft.EntityFrameworkCore.SqlServer` | `9.0.23` | Code-First erişim ve LINQ |
| **Migration** | `Microsoft.EntityFrameworkCore.Tools` | `9.0.23` | `InitialCreate` şema yönetimi |
| **Kimlik** | `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | `9.0.22` | Üyelik, hash ve roller |
| **Oturum** | `ISession` + `System.Text.Json` | `60 dk` timeout | JSON sepet yönetimi |
| **Arayüz** | Bootstrap 5 · `_Layout.cshtml` · `site.css` | Responsive | Ortak şablon ve stil |

---

## Proje Klasör Yapısı ve Rotalar

```text
ModaStore/
├── ModaStore.sln
└── ModaStore/
    ├── ModaStore.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── Data/
    │   ├── ApplicationDbContext.cs
    │   └── DbInitializer.cs
    ├── Helpers/
    │   └── CartSessionHelper.cs
    ├── Migrations/
    │   ├── 20261218164828_InitialCreate.cs
    │   ├── 20261218164828_InitialCreate.Designer.cs
    │   └── ApplicationDbContextModelSnapshot.cs
    ├── Models/
    │   ├── ApplicationUser.cs
    │   ├── Category.cs
    │   ├── Product.cs
    │   ├── Order.cs
    │   ├── OrderDetail.cs
    │   └── CartItem.cs
    ├── Pages/
    │   ├── Index.cshtml(.cs)
    │   ├── Account/          # Login, Register, Logout, AccessDenied
    │   ├── Admin/            # Index, Categories/, Products/
    │   ├── Cart/             # Index
    │   ├── Orders/           # Checkout, Index, Details
    │   ├── Products/         # Index, Details
    │   └── Shared/           # _Layout.cshtml, _ValidationScriptsPartial.cshtml
    └── wwwroot/
        ├── css/site.css
        ├── js/site.js
        ├── favicon.svg
        └── images/products/
```

---

## Veritabanı Şeması ve İlişkiler

- **Parasal Hassasiyet:** `Product.Price`, `Order.TotalAmount` ve `OrderDetail.UnitPrice` alanları `decimal(18,2)` olarak yapılandırılmıştır.
- **Tablolar:** `Categories`, `Products`, `Orders`, `OrderDetails` ve ASP.NET Core Identity tabloları (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, vb.).
- **Otomatik Kurulum (`DbInitializer.SeedAsync`):** Uygulama açılışında `MigrateAsync()` çağrılır; `Admin` ve `User` rolleri, test hesapları ve boşsa seed katalog oluşturulur.

---

## Başlangıç (Seed) Kataloğu ve Test Hesapları

### Seed Ürünler (5 Kategori, 10 Ürün)

| Kategori | Ürün Adı | Fiyat | İlk Stok | Beden |
| :--- | :--- | :---: | :---: | :--- |
| Tişört | Heavyweight Oversize Siyah Tişört | 499,90 ₺ | 40 | S, M, L, XL |
| Tişört | Basic Beyaz Pamuklu Tişört | 349,90 ₺ | 55 | S, M, L, XL |
| Sweatshirt & Hoodie | Şardonlu Gri Kapüşonlu Hoodie | 999,00 ₺ | 25 | M, L, XL |
| Sweatshirt & Hoodie | Antrasit Fermuarlı Sweatshirt | 1.149,90 ₺ | 18 | S, M, L |
| Pantolon | Haki Kargo Pantolon | 1.299,00 ₺ | 20 | 30, 32, 34, 36 |
| Pantolon | Slim Fit Koyu Mavi Jean | 1.199,90 ₺ | 30 | 30, 32, 34 |
| Dış Giyim | Siyah Bomber Ceket | 2.199,00 ₺ | 12 | M, L, XL |
| Dış Giyim | Klasik Denim Ceket | 1.899,00 ₺ | 10 | S, M, L |
| Aksesuar | Siyah Kanvas Sırt Çantası | 849,00 ₺ | 22 | Standart |
| Aksesuar | Minimalist Beyaz Kep Şapka | 299,00 ₺ | 35 | Ayarlanabilir |

### Varsayılan Hesaplar

| Rol | E-posta | Şifre | Varsayılan Bilgi |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@modastore.com` | `Admin123!` | Mağaza Yöneticisi · Merkez Ofis, İstanbul |
| **User** | `musteri@modastore.com` | `User123!` | Örnek Müşteri · Örnek Mah. Atatürk Cad. No: 10 |

---

## Kurulum ve Çalıştırma

1. **Repoyu klonlayın:**

   ```bash
   git clone [https://github.com/emirhansartik/ModaStore-Ecommerce-RazorPages.git](https://github.com/emirhansartik/ModaStore-Ecommerce-RazorPages.git)
   cd ModaStore-Ecommerce-RazorPages
   ```

2. **Bağlantı dizesini ayarlayın:**
   `ModaStore/ModaStore/appsettings.json` içindeki `ConnectionStrings:DefaultConnection` değerini kendi SQL Server örneğinize (`SQLEXPRESS`, LocalDB vb.) göre güncelleyin.

3. **Çalıştırın:**

   - **Visual Studio:** `ModaStore.sln` dosyasını açıp `https` profiliyle başlatın (`https://localhost:7115`).
   - **CLI:**

     ```bash
     dotnet run --project ModaStore/ModaStore/ModaStore.csproj
     ```

---

## Geliştirici

**Emirhan Sartık** — [GitHub](https://github.com/emirhansartik)
