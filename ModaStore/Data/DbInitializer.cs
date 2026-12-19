using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ModaStore.Models;

namespace ModaStore.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Bekleyen migration varsa otomatik uygular
        await context.Database.MigrateAsync();

        // Roller
        string[] roles = { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Varsayılan Admin hesabı
        const string adminEmail = "admin@modastore.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Mağaza Yöneticisi",
                EmailConfirmed = true,
                Address = "Merkez Ofis, İstanbul"
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Varsayılan müşteri hesabı
        const string userEmail = "musteri@modastore.com";
        if (await userManager.FindByEmailAsync(userEmail) == null)
        {
            var customer = new ApplicationUser
            {
                UserName = userEmail,
                Email = userEmail,
                FullName = "Örnek Müşteri",
                EmailConfirmed = true,
                Address = "Örnek Mah. Atatürk Cad. No: 10"
            };

            var result = await userManager.CreateAsync(customer, "User123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(customer, "User");
            }
        }

        // Örnek kategori ve giyim ürünleri
        if (!await context.Categories.AnyAsync())
        {
            var tisort = new Category { Name = "Tişört", Description = "Günlük ve oversize pamuklu tişörtler" };
            var sweatshirt = new Category { Name = "Sweatshirt & Hoodie", Description = "Mevsimlik ve kışlık kapüşonlu modeller" };
            var pantolon = new Category { Name = "Pantolon", Description = "Jean, kargo ve chino pantolonlar" };
            var disGiyim = new Category { Name = "Dış Giyim", Description = "Ceket, mont ve trençkot modelleri" };
            var aksesuar = new Category { Name = "Aksesuar", Description = "Şapka, kemer ve çanta seçenekleri" };

            context.Categories.AddRange(tisort, sweatshirt, pantolon, disGiyim, aksesuar);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                new Product
                {
                    Name = "Heavyweight Oversize Siyah Tişört",
                    Price = 499.90m,
                    Stock = 40,
                    Size = "S, M, L, XL",
                    Description = "%100 pamuk, 240 gsm kalın dokulu rahat kesim siyah tişört.",
                    ImageUrl = "/images/products/siyah-oversize-tisort.jpeg",
                    CategoryId = tisort.Id
                },
                new Product
                {
                    Name = "Basic Beyaz Pamuklu Tişört",
                    Price = 349.90m,
                    Stock = 55,
                    Size = "S, M, L, XL",
                    Description = "Günlük kullanıma uygun nefes alan bisiklet yaka beyaz tişört.",
                    ImageUrl = "/images/products/beyaz-basic-tisort.jpeg",
                    CategoryId = tisort.Id
                },
                new Product
                {
                    Name = "Şardonlu Gri Kapüşonlu Hoodie",
                    Price = 999.00m,
                    Stock = 25,
                    Size = "M, L, XL",
                    Description = "İçi polarlı, kanguru cepli kışlık gri sweatshirt.",
                    ImageUrl = "/images/products/gri-hoodie.jpeg",
                    CategoryId = sweatshirt.Id
                },
                new Product
                {
                    Name = "Antrasit Fermuarlı Sweatshirt",
                    Price = 1149.90m,
                    Stock = 18,
                    Size = "S, M, L",
                    Description = "Dik yaka, tam fermuarlı rahat kesim sweatshirt.",
                    ImageUrl = "/images/products/antrasit-fermuarli-sweatshirt.jpeg",
                    CategoryId = sweatshirt.Id
                },
                new Product
                {
                    Name = "Haki Kargo Pantolon",
                    Price = 1299.00m,
                    Stock = 20,
                    Size = "30, 32, 34, 36",
                    Description = "Çok cepli, esnek gabardin kumaş rahat kalıp kargo pantolon.",
                    ImageUrl = "/images/products/haki-kargo-pantolon.jpeg",
                    CategoryId = pantolon.Id
                },
                new Product
                {
                    Name = "Slim Fit Koyu Mavi Jean",
                    Price = 1199.90m,
                    Stock = 30,
                    Size = "30, 32, 34",
                    Description = "Hafif likralı, dayanıklı denim kumaş jean pantolon.",
                    ImageUrl = "/images/products/koyu-mavi-jean.jpeg",
                    CategoryId = pantolon.Id
                },
                new Product
                {
                    Name = "Siyah Bomber Ceket",
                    Price = 2199.00m,
                    Stock = 12,
                    Size = "M, L, XL",
                    Description = "Su itici dış yüzey, astarlı mevsimlik bomber ceket.",
                    ImageUrl = "/images/products/siyah-bomber-ceket.jpeg",
                    CategoryId = disGiyim.Id
                },
                new Product
                {
                    Name = "Klasik Denim Ceket",
                    Price = 1899.00m,
                    Stock = 10,
                    Size = "S, M, L",
                    Description = "Klasik düğmeli yaka, regular fit kot ceket.",
                    ImageUrl = "/images/products/klasik-denim-ceket.jpeg",
                    CategoryId = disGiyim.Id
                },
                new Product
                {
                    Name = "Siyah Kanvas Sırt Çantası",
                    Price = 849.00m,
                    Stock = 22,
                    Size = "Standart",
                    Description = "15.6 inç laptop bölmeli günlük kanvas çanta.",
                    ImageUrl = "/images/products/siyah-kanvas-canta.jpeg",
                    CategoryId = aksesuar.Id
                },
                new Product
                {
                    Name = "Minimalist Beyaz Kep Şapka",
                    Price = 299.00m,
                    Stock = 35,
                    Size = "Ayarlanabilir",
                    Description = "Arka tokalı ayarlanabilir pamuklu kep şapka.",
                    ImageUrl = "/images/products/beyaz-kep-sapka.jpeg",
                    CategoryId = aksesuar.Id
                }
            );

            await context.SaveChangesAsync();
        }
    }
}