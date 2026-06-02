using Microsoft.EntityFrameworkCore;
using ZiyaliDairyMVC.Data;
using ZiyaliDairyMVC.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC servisleri
builder.Services.AddControllersWithViews();

// SQLite + Entity Framework Core bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session ayarı
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Veritabanını migration ile oluşturma/güncelleme ve başlangıç verilerini ekleme
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();

    if (!context.AdminUsers.Any())
    {
        context.AdminUsers.Add(new AdminUser
        {
            Username = "admin",
            Password = "1234"
        });

        context.SaveChanges();
    }

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category
            {
                Name = "Süt",
                Description = "Doğal çiftliklerden temin edilen günlük süt çeşitleri"
            },
            new Category
            {
                Name = "Yoğurt",
                Description = "Kendi imalatımız olan katkısız yoğurt çeşitleri"
            },
            new Category
            {
                Name = "Kefir",
                Description = "Kendi imalatımız olan doğal kefir çeşitleri"
            },
            new Category
            {
                Name = "Ayran",
                Description = "Kendi imalatımız olan doğal ayran çeşitleri"
            },
            new Category
            {
                Name = "Kaymak",
                Description = "Kendi imalatımız olan doğal ve taze kaymak çeşitleri"
            },
            new Category
            {
                Name = "Peynir Çeşitleri",
                Description = "Kahvaltılık ve yöresel peynir çeşitleri"
            },
            new Category
            {
                Name = "Sütlü Tatlılar",
                Description = "Kendi imalatımız olan günlük ve taze sütlü tatlı çeşitleri"
            }
        );

        context.SaveChanges();
    }

    if (!context.Products.Any())
    {
        var milkCategory = context.Categories.FirstOrDefault(c => c.Name == "Süt");
        var yogurtCategory = context.Categories.FirstOrDefault(c => c.Name == "Yoğurt");
        var kefirCategory = context.Categories.FirstOrDefault(c => c.Name == "Kefir");
        var ayranCategory = context.Categories.FirstOrDefault(c => c.Name == "Ayran");
        var kaymakCategory = context.Categories.FirstOrDefault(c => c.Name == "Kaymak");
        var cheeseCategory = context.Categories.FirstOrDefault(c => c.Name == "Peynir Çeşitleri");
        var dessertCategory = context.Categories.FirstOrDefault(c => c.Name == "Sütlü Tatlılar");

        context.Products.AddRange(
            new Product
            {
                Name = "İnek Sütü",
                Description = "Doğal çiftliklerden temin edilen günlük taze inek sütüdür. Gerekli sertifika ve kalite kontrollerine uygun şekilde sunulur. Litre fiyatı 60 TL’dir.",
                Price = 60,
                StockQuantity = 100,
                ImageUrl = "/images/inek-sutu.png",
                CategoryId = milkCategory!.Id
            },
            new Product
            {
                Name = "Jersey Sütü",
                Description = "Doğal çiftliklerden temin edilen, yoğun kıvamı ve lezzetiyle öne çıkan Jersey sütüdür. Gerekli sertifika ve kalite kontrollerine uygun şekilde sunulur. Litre fiyatı 60 TL’dir.",
                Price = 60,
                StockQuantity = 100,
                ImageUrl = "/images/jersey-sutu.png",
                CategoryId = milkCategory!.Id
            },
            new Product
            {
                Name = "1 kg İnek Yoğurdu",
                Description = "Kendi imalatımız olan, katkı maddesi içermeyen doğal ve taze inek yoğurdudur. Günlük tüketim için ideal, geleneksel yoğurt lezzeti sunar.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/inek-yogurdu-1kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "2 kg İnek Yoğurdu",
                Description = "Kendi imalatımız olan, katkı maddesi içermeyen doğal ve kıvamlı inek yoğurdudur. Aile tüketimi için uygun, taze ve güvenilir bir yoğurt çeşididir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/inek-yogurdu-2kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "3 kg İnek Yoğurdu",
                Description = "Kendi imalatımız olan, doğal içeriği ve kıvamlı yapısıyla sofralara uygun inek yoğurdudur. Katkı maddesi içermez.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/inek-yogurdu-3kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "5 kg İnek Yoğurdu",
                Description = "Kendi imalatımız olan, geniş aile tüketimi için uygun, katkı maddesi içermeyen doğal ve taze inek yoğurdudur. Geleneksel yoğurt lezzetini sofralara taşır.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/inek-yogurdu-5kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "1 kg Jersey Yoğurdu",
                Description = "Kendi imalatımız olan Jersey yoğurdu, yoğun lezzeti ve kıvamlı yapısıyla öne çıkar. Katkı maddesi içermez, doğal ve taze olarak hazırlanır.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/jersey-yogurdu-1kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "1 kg Manda Yoğurdu",
                Description = "Kendi imalatımız olan manda yoğurdu, yoğun kıvamı ve özel lezzetiyle öne çıkar. Katkı maddesi içermeyen doğal bir üründür.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/manda-yogurdu-1kg.png",
                CategoryId = yogurtCategory!.Id
            },
            new Product
            {
                Name = "Kefir",
                Description = "Kendi imalatımız olan, katkı maddesi içermeyen doğal ve ferahlatıcı kefir çeşididir. Günlük tüketim için ideal süt bazlı içeceklerden biridir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/kefir-1l.png",
                CategoryId = kefirCategory!.Id
            },
            new Product
            {
                Name = "Ayran",
                Description = "Kendi imalatımız olan, katkı maddesi içermeyen doğal, taze ve ferahlatıcı ayran çeşididir. Günlük tüketim için uygundur.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/ayran-1l.png",
                CategoryId = ayranCategory!.Id
            },
            new Product
            {
                Name = "Küçük Ayran",
                Description = "Kendi imalatımız olan küçük ayran, pratik tüketim için hazırlanır. Katkı maddesi içermez, doğal ve ferahlatıcı bir içecektir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/ayran-250ml.png",
                CategoryId = ayranCategory!.Id
            },
            new Product
            {
                Name = "Kaymak",
                Description = "Kendi imalatımız olan Ziyali kaymak, kahvaltılar için doğal, taze ve yoğun kıvamlı bir lezzettir. Katkı maddesi içermez.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/kaymak.png",
                CategoryId = kaymakCategory!.Id
            },
            new Product
            {
                Name = "Beyaz Peynir",
                Description = "Kahvaltı sofraları için tercih edilen, taze ve lezzetli beyaz peynir çeşididir. Doğal ve güvenilir ürün anlayışıyla sunulur.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/beyaz-peynir.png",
                CategoryId = cheeseCategory!.Id
            },
            new Product
            {
                Name = "Kaşar Peyniri",
                Description = "Tost, kahvaltı ve yemeklerde kullanılabilecek lezzetli kaşar peyniri çeşididir. Taze ve pratik kullanıma uygun bir üründür.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/kasar-peyniri.png",
                CategoryId = cheeseCategory!.Id
            },
            new Product
            {
                Name = "Lor Peyniri",
                Description = "Hafif ve taze yapısıyla kahvaltılarda, böreklerde ve günlük tüketimde tercih edilebilecek lor peyniri çeşididir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/lor-peyniri.png",
                CategoryId = cheeseCategory!.Id
            },
            new Product
            {
                Name = "Tulum Peyniri",
                Description = "Yoğun aromalı ve geleneksel lezzete sahip tulum peyniri çeşididir. Kahvaltı sofraları için güçlü ve karakteristik bir lezzet sunar.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/tulum-peyniri.png",
                CategoryId = cheeseCategory!.Id
            },
            new Product
            {
                Name = "Sütlaç",
                Description = "Kendi imalatımız olan, günlük sütle hazırlanan geleneksel sütlaçtır. Hafif, taze ve sütlü tatlı sevenler için lezzetli bir seçenektir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/sutlac.png",
                CategoryId = dessertCategory!.Id
            },
            new Product
            {
                Name = "Kazandibi",
                Description = "Kendi imalatımız olan, geleneksel lezzetiyle hazırlanan taze kazandibidir. Sütlü tatlı çeşitlerimiz arasında sevilen klasik ürünlerden biridir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/kazandibi.png",
                CategoryId = dessertCategory!.Id
            },
            new Product
            {
                Name = "Tavukgöğsü",
                Description = "Kendi imalatımız olan, hafif yapısı ve sütlü lezzetiyle öne çıkan tavukgöğsü tatlısıdır. Günlük ve taze sütlü tatlı seçeneklerimizdendir.",
                Price = 0,
                StockQuantity = 100,
                ImageUrl = "/images/tavukgogsu.png",
                CategoryId = dessertCategory!.Id
            }
        );

        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
