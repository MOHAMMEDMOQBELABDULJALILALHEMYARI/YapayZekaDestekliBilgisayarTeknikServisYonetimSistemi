# Bilgisayar Teknik Servis Yönetim Sistemi

**Fırat Üniversitesi – Teknoloji Fakültesi – Yazılım Mühendisliği Bölümü**  
**Ders:** YMH219 - Nesne Tabanlı Programlama (2026-2027 Güz)  
**Geliştirici:** 240541605 Mohammed Moqbel Abduljalil AL HEMYARI  

---

## 📌 Proje Hakkında
Bilgisayar Teknik Servis Yönetim Sistemi; teknik servis işletmelerinde müşteri kayıtları, cihaz bilgileri, yedek parça stokları ve arıza/servis süreçlerini tek bir masaüstü uygulaması üzerinden yönetmek için geliştirilmiştir. Uygulama, **Google Gemini API** entegrasyonu sayesinde veritabanındaki güncel yedek parça stoklarını okuyarak yapay zekâ destekli ön arıza teşhisi ve parça önerisi sunar.

## ✨ Temel Özellikler
- **Canlı Dashboard (`MainForm`):** Toplam müşteri, toplam cihaz, bekleyen ve tamamlanan servis sayılarını anlık olarak gösteren istatistik kartları (`Activated` olayı ile otomatik yenileme).
- **Müşteri Yönetimi (`CustomerForm`):** Müşteri ekleme, güncelleme, silme ve DevExpress `GridControl` ile hızlı arama/listeleme.
- **Cihaz Yönetimi (`DeviceForm`):** Müşterilerle ilişkili (`1-N`) cihaz kayıtları (marka, model, seri numarası, cihaz türü).
- **Yedek Parça ve Stok Yönetimi (`SparePartForm`):** Parça adı, stok adedi (`StockQuantity`) ve birim fiyat (`UnitPrice`) takibi.
- **Servis Kayıtları ve Yapay Zekâ Ön Teşhis (`ServiceRecordForm`):** Arıza kaydı yönetimi ve `Google Gemini API` ile stok farkındalıklı Türkçe ön teşhis üretimi.

## 🛠️ Kullanılan Teknolojiler
- **Dil / Platform:** C# / .NET Windows Forms (WinForms)
- **Arayüz (UI):** DevExpress WinForms (`WXI` Skin, `RibbonControl`, `GridControl`)
- **Veritabanı / ORM:** Entity Framework (`AppDbContext`)
- **Yapay Zekâ:** Google Gemini API (`gemini-3.5-flash-lite`)

## 🚀 Kurulum ve Çalıştırma
1. Bu depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/KULLANICI_ADINIZ/BilgisayarTeknikServis.git](https://github.com/KULLANICI_ADINIZ/BilgisayarTeknikServis.git)
