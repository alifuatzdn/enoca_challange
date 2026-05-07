# Enoca Kargo Desi Hesaplama ve Sipariş Yönetimi API

Bu proje, sipariş oluşturma esnasında girilen desi bilgisine göre otomatik olarak en uygun kargo firmasını seçen ve maliyeti hesaplayan bir .NET 6 RESTful API projesidir.

## Proje Hakkında

Proje doğrultusunda sistem, girilen desi bilgisini aratarak tüm kargo firmalarının ("Carrier") yapılandırmalarını ("CarrierConfiguration") tarar. Eğer sisteme girilmiş bir desi değerini kapsayan fiyatlandırmalar mevcutsa, **bu desi aralığındaki en ucuz fiyatı (“CarrierCost”)** veren kargo firmasını siparişe (“Order”) atar. 

Eğer girilen desi tanımına uygun bir desi aralığı bulunamazsa, sistemde sisteme girilen desi değerine en yakın olan yapılandırma kuralını (örneğin Max Desi'si 10 olan ve desi değeri 15 girilen durum) bulur. Aradaki desi farkını kargo firmasının `CarrierPlusDesiCost` değeriyle çarpar, kargonun taban bedeline ekler ve oluşan fiyatlarla en ucuz olan kargo firmasını siparişe atar.

## Kullanılan Teknolojiler ve Mimari

- **Framework:** .NET 6.0 (Web API)
- **Mimari:** N-Tier Architecture (Çok Katmanlı Mimari - API, BLL, DAL, Application)
- **Veritabanı:** MSSQL Server
- **ORM:** Entity Framework Core 6.0 (Code-First)
- **Tasarım Deseni:** Generic Repository Pattern & Dependency Injection
- **Dökümantasyon:** Swagger (OpenAPI)
- **Veri Taşıma:** DTO (Data Transfer Object) Pattern

## Proje Katmanları

- `EnocaChallenge.API` (Presentation / Sunum Katmanı): Controller'ların ve route'ların bulunduğu başlangıç katmanı.
- `EnocaChallenge.Application` (İş Kuralları & Servisler): DTO sınıfları, interfaceler ve asıl desi hesaplama algoritmasını içeren `OrderService` gibi sınıfların bulunduğu yer.
- `EnocaChallenge.BLL` (Business Logic / Core): Veritabanı tablolarına karşılık gelen temel Entity (Carrier, Order, CarrierConfiguration vb.) sınıfları.
- `EnocaChallenge.DAL` (Veri Erişim): Entity Framework `AppDbContext`, katmanlar arası bağlantıyı sağlayan Generic ve Özelleşmiş Repository implementasyonları.

## Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın.
2. Veritabanı bağlantı dizesini (`ConnectionString`) kendi SQL Server'ınıza göre `EnocaChallenge.API/appsettings.json` dosyasından güncelleyin:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EnocaChallengeDb;Trusted_Connection=True;"
   }
   ```
3. Veritabanı tablolarını oluşturmak için Package Manager Console'da veya terminalde:
   * Entity Framework aracı ile: `dotnet ef database update --project EnocaChallenge.DAL --startup-project EnocaChallenge.API` komutunu çalıştırın.
   * veya proje ana dizinindeki `database_script.sql` dosyasını Management Studio da çalıştırın.
4. `EnocaChallenge.API` klasörüne gidip `dotnet run` komutu ile uygulamayı başlatın.
5. Tarayıcıdan `https://localhost:7198/swagger` veya `http://localhost:5032/swagger` (portlar terminaldeki çıktıya göre değişebilir) adresinden Swagger arayüzüne ulaşabilirsiniz.