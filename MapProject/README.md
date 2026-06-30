# Coğrafi Bilgi Sistemi (GIS) Web API Projesi

Bu proje, **Başarsoft Yazılım Geliştirme Stajı** (Haziran - Ağustos 2026) kapsamında geliştirilmektedir. Amaç, .NET ekosistemi ile PostGIS tabanlı coğrafi veri yönetimini öğrenmektir.

##  Proje Durumu: Tam CRUD Operasyonları
Backend altyapısı, veritabanındaki coğrafi verilerin tamamını (Create, Read, Update, Delete) yönetebilecek seviyeye getirilmiştir.

### 🛠 Teknolojiler
* **Backend:** .NET 8 (Web API)
* **Veritabanı:** PostgreSQL + PostGIS (Mekansal eklenti)
* **ORM:** EF Core (DB-First)
* **CBS Kütüphanesi:** NetTopologySuite (NTS)

### 📌 Tamamlanan Görevler
- [x] **Setup:** PostgreSQL, PostGIS ve EF Core entegrasyonu.
- [x] **GET (Read):** Geometrik verinin parçalanarak enlem/boylam (X, Y) olarak sunulması.
- [x] **POST (Create):** WKT formatı dönüşümü ile yeni lokasyon ekleme.
- [x] **PUT (Update):** ID bazlı, WKT dönüşümlü lokasyon güncelleme.
- [x] **DELETE (Delete):** ID bazlı kayıt silme.

### 🚀 Nasıl Çalıştırılır?
1. `appsettings.json` dosyasında `DefaultConnection` kısmına kendi veritabanı şifreni gir.
2. Projeyi Rider/VS üzerinden başlat.
3. `/swagger` adresinden tüm API uç noktalarını (CRUD) test edebilirsin.