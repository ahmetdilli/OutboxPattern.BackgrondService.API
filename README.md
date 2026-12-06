Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# OutboxPattern.BackgroundService.API

.NET 9 ile geliştirilmiş, Outbox Pattern yaklaşımını BackgroundService kullanarak uygulayan ASP.NET Core Web API örneğidir.

## İçindekiler

- [Genel Bakış](#genel-bakış)
- [Mimari](#mimari)
- [Gereksinimler](#gereksinimler)
- [Kurulum](#kurulum)
- [Yapılandırma](#yapılandırma)
- [Çalıştırma](#çalıştırma)
- [API Kullanımı](#api-kullanımı)
- [Outbox Akışı](#outbox-akışı)
- [Proje Yapısı](#proje-yapısı)
- [Testler](#testler)
- [Sorun Giderme](#sorun-giderme)
- [Lisans](#lisans)

## Genel Bakış

Bu uygulama, bir iş verisi ile bu veriye bağlı domain/integration event'in aynı transaction içinde güvenilir biçimde kaydedilmesini ve event'in daha sonra arka plan işlemiyle yayımlanmasını gösterir.

Outbox Pattern, veritabanı işlemi başarılı olduğu hâlde mesajın yayımlanamaması veya mesaj yayımlandığı hâlde veritabanı işleminin geri alınması gibi dağıtık sistemlerdeki tutarsızlık risklerini azaltır.

Temel yaklaşım:

1. API isteği iş verisini ve outbox mesajını aynı veritabanı transaction'ı içinde kaydeder.
2. `BackgroundService`, işlenmemiş outbox kayıtlarını belirli aralıklarla tarar.
3. Mesajlar hedef broker veya handler'a yayımlanır.
4. Başarılı kayıtlar işlenmiş olarak işaretlenir; hatalı kayıtlar yeniden denenir.

## Mimari

Client
  |
  v
ASP.NET Core Web API
  |
  +--> Business data + Outbox message
        (same database transaction)
                    |
                    v
          BackgroundService worker
                    |
                    v
       Message publisher / event handler

## Gereksinimler

- .NET 9 SDK
- Uygulamanın kullandığı veritabanı sunucusu
- Projede tanımlı harici servisler veya mesajlaşma altyapısı

Kullanılan bağımlılıkların kesin listesi için `.csproj` dosyalarını ve `appsettings*.json` dosyalarını inceleyin.

## Database Migration Yaparak DB Oluşturma

1.
add-migration outboxpattern_mg

2.
update-database


Package Manager Console (PMC) Komutları: (Visual Studio)

• Add-Migration <MigrationAdi>: Yeni bir migration ekler.
• Update-Database: Değişiklikleri veritabanına işler.
• Remove-Migration: Son oluşturulan migration'ı geri alır/siler.
• Update-TargetMigration <MigrationAdi>: Veritabanını belirtilen migration seviyesine getirir (geri alma veya ileri sarma için).
• Script-Migration: Veritabanı güncellemeleri için SQL script çıktısı alır.


## Kurulum

git clone <repository-url>
cd OutboxPattern.BackgroundService.API
dotnet restore
dotnet build

`<repository-url>` değerini projenin Git deposu adresiyle değiştirin.

## Yapılandırma

Ortam bağımlı ayarları `appsettings.json`, `appsettings.Development.json` veya ortam değişkenleri üzerinden tanımlayın.

Gizli bilgileri kaynak koduna ya da Git deposuna eklemeyin. Production ortamında güvenli secret yönetimi kullanın.

## Çalıştırma

dotnet run

Development ortamında:

dotnet run --environment Development

Uygulama başladığında konsolda gösterilen HTTP/HTTPS adresini kullanın. Swagger etkinse `/swagger` adresinden API dokümantasyonuna erişebilirsiniz.


## FluentEmail i çalıştırma

cmd den smtp4dev komutu çalıştır ve http://localhost:5000/ adresine git


## IServiceProvider Kodu Kullanımı

Nedir?
• IServiceProvider, .NET Core'un yerleşik Dependency Injection (DI) altyapısının kalbidir.
• Program.cs (veya eski sürümlerde Startup.cs) içinde tanımladığınız servislerin kayıtlı olduğu Dependency Injection Container (Servis Konteyneri) üzerinden örnek (instance) talep edildiğinde arkada çalışan yapıdır.

Ör:
var scoped = serviceProvider.CreateScope();

Context almak için;
var context = scoped.ServiceProvider.GetRequiredService<ApplicationDbContext>();

IFluentEmail almak için;
var fluentEmail = scoped.ServiceProvider.GetRequiredService<IFluentEmail>();

## API Kullanımı

Endpoint listesi ve istek modelleri için Swagger arayüzünü veya controller tanımlarını kullanın. Genel istek örneği:

POST /api/<resource>
Content-Type: application/json

{
  "property": "value"
}

Gerçek endpoint ve payload bilgilerini uygulamadaki controller ve DTO tanımlarıyla eşleştirin.

## Outbox Akışı

- İş verisi ve outbox mesajı aynı transaction kapsamındadır.
- Worker yalnızca işlenmemiş kayıtları ele alır.
- Başarılı yayımlama sonrasında kayıt işlenmiş olarak işaretlenir.
- Geçici hatalar için yeniden deneme mekanizması uygulanır.
- Mesaj tüketicileri idempotent tasarlanmalıdır; aynı mesaj birden fazla kez işlenebilir.

## Proje Yapısı

OutboxPattern.BackgroundService.API/
├── Controllers/       # HTTP endpoint'leri
├── Data/              # DbContext ve veri erişim bileşenleri
├── Models/            # Entity ve DTO modelleri
├── Services/          # Outbox worker ve uygulama servisleri
├── Program.cs         # Uygulama başlangıç yapılandırması
└── appsettings*.json  # Ortam ayarları

Klasör adları projedeki gerçek yapıya göre farklılık gösterebilir.

## Testler

Çözümde test projesi varsa testleri şu komutla çalıştırın:

dotnet test

## Sorun Giderme

### Worker mesaj işlemiyor

- Veritabanı bağlantısını kontrol edin.
- Outbox kayıtlarının işlenmemiş durumda olduğunu doğrulayın.
- Worker'ın log çıktısını inceleyin.
- Mesaj broker'ı veya publisher bağlantısını kontrol edin.

### Uygulama başlamıyor

- .NET 9 SDK sürümünü doğrulayın: `dotnet --info`
- Yapılandırma değerlerini kontrol edin.
- `dotnet build` çıktısını inceleyin.

## Lisans

Bu proje için lisans belirtilmemiştir. Kullanım ve dağıtım koşulları için proje sahibine başvurun.

This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the content flows logically from one topic to the next.

### DB De Kullanılan Trigger Script

 CREATE TRIGGER trg_GetOrders_AfterInsertUpdate
ON GetOrders
AFTER INSERT, UPDATE
AS
BEGIN
    -- Gereksiz satır sayısı mesajlarını engelleyerek performansı artırır
    SET NOCOUNT ON;

    -- İşlemin INSERT mi yoksa UPDATE mi olduğunu belirler
    DECLARE @EventType NVARCHAR(50);
    IF EXISTS (SELECT * FROM deleted)
        SET @EventType = 'OrderUpdated';
    ELSE
        SET @EventType = 'OrderCreated';

    -- Etkilenen tüm satırları (toplu işlemler dahil) Outbox tablosuna ekler
    INSERT INTO GetOrderOutboxes (
        Id,            -- Outbox kaydının benzersiz kimliği (GUID)
        OrderId,
        IsCompleted,
        IsFailed,
        CreateAt,
        TryCount
    )
    SELECT 
        NEWID(),
        i.Id,
        'False',
        'False',
        GETUTCDATE(),
        0
    FROM inserted i;
END;
GO