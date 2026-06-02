# Ziyali Süt ve Süt Ürünleri

Bu proje, süt ve süt ürünleri üreten/satan örnek bir marka için geliştirilmiş ASP.NET Core MVC tabanlı web sitesidir.

## Proje Amacı

Ziyali Süt ve Süt Ürünleri web sitesi; ürünlerin listelenmesi, ürün detaylarının görüntülenmesi, iletişim mesajlarının alınması ve yönetim paneli üzerinden ürün/kategori yönetimi yapılması amacıyla geliştirilmiştir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQLite
- Razor Views
- Bootstrap
- Session Based Authentication

## Proje Özellikleri

### Kullanıcı Tarafı

- Ana sayfa
- Ürün listeleme
- Ürün detay görüntüleme
- Kategoriye göre ürün filtreleme
- Hakkımızda sayfası
- İletişim formu

### Yönetim Paneli

- Yönetim girişi
- Yönetim paneli
- Ürün ekleme
- Ürün listeleme
- Ürün düzenleme
- Ürün silme
- Kategori ekleme
- Kategori listeleme
- Kategori düzenleme
- Kategori silme
- İletişim mesajlarını görüntüleme

## Admin Giriş Bilgileri

Kullanıcı adı: admin  
Şifre: 1234

## Veritabanı

Proje SQLite veritabanı kullanmaktadır.

Veritabanı dosyası:

ziyali_sut_urunleri.db

## Proje Yapısı

ZiyaliDairyMVC
- Controllers
- Data
- Models
- Views
- wwwroot
- Program.cs
- appsettings.json
- README.md

## Models

- Category
- Product
- ContactMessage
- AdminUser

## Controllers

- HomeController
- ProductsController
- ContactController
- AdminController
- AdminProductsController
- AdminCategoriesController

## Çalıştırma

Projeyi çalıştırmak için terminalde proje klasörüne girilir:

cd ZiyaliDairyMVC

Paketler yüklenir:

dotnet restore

Proje derlenir:

dotnet build

Proje çalıştırılır:

dotnet run

Tarayıcıda terminalde verilen localhost adresi açılır.

## Gereksinimler

- .NET SDK
- Visual Studio Code
- C# Dev Kit
- SQLite Viewer

## Geliştirici

İsmail Tatlı
