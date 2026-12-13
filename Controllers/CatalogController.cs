using Microsoft.AspNetCore.Mvc;
using sakvoyage.Models;

namespace sakvoyage.Controllers
{
    public class CatalogController : Controller
    {
        public IActionResult Index(
            string? category,
            string? search,
            decimal? minPrice,
            decimal? maxPrice,
            string? size,
            string? material,
            string? color,
            string? brand,
            string? sort,
            bool sale = false)
        {
            // Тимчасові товари для перевірки каталогу
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Мала валіза ручна поклажа",
                    Category = "suitcases",
                    Price = 3600,
                    Size = "S",
                    Material = "ABS-пластик",
                    Color = "Чорний",
                    Brand = "Travelite",
                    StockQuantity = 10,
                    IsPopular = true
                },

                new Product
                {
                    Id = 2,
                    Name = "Дорожній рюкзак ручна поклажа",
                    Category = "backpacks",
                    Price = 3512,
                    OldPrice = 4390,
                    Material = "Поліестер",
                    Color = "Чорний",
                    Brand = "Travelite",
                    StockQuantity = 8,
                    IsPopular = true
                },

                new Product
                {
                    Id = 3,
                    Name = "Бананка міська",
                    Category = "waistbags",
                    Price = 1293,
                    OldPrice = 1990,
                    Material = "Поліестер",
                    Color = "Бежевий",
                    StockQuantity = 15,
                    IsPopular = true
                },

                new Product
                {
                    Id = 4,
                    Name = "Чоловічий шкіряний гаманець",
                    Category = "wallets",
                    Price = 1450,
                    Material = "Шкіра",
                    Color = "Коричневий",
                    StockQuantity = 12,
                    IsPopular = true
                },

                new Product
                {
                    Id = 5,
                    Name = "Середня дорожня валіза",
                    Category = "suitcases",
                    Price = 4200,
                    OldPrice = 4800,
                    Size = "M",
                    Material = "Полікарбонат",
                    Color = "Синій",
                    Brand = "Travelite",
                    StockQuantity = 7
                },

                new Product
                {
                    Id = 6,
                    Name = "Велика дорожня валіза",
                    Category = "suitcases",
                    Price = 5490,
                    Size = "L",
                    Material = "Поліпропілен",
                    Color = "Бежевий",
                    Brand = "Samsonite",
                    StockQuantity = 5,
                    IsNew = true
                },

                new Product
                {
                    Id = 7,
                    Name = "Компактна жіноча сумка",
                    Category = "bags",
                    Price = 1890,
                    Material = "Шкіра",
                    Color = "Чорний",
                    StockQuantity = 9
                },

                new Product
                {
                    Id = 8,
                    Name = "Дорожній органайзер",
                    Category = "accessories",
                    Price = 590,
                    Material = "Поліестер",
                    Color = "Сірий",
                    StockQuantity = 20
                },

                new Product
                {
                    Id = 9,
                    Name = "Валіза для ручної поклажі",
                    Category = "suitcases",
                    Price = 2990,
                    OldPrice = 3500,
                    Size = "S",
                    Material = "ABS-пластик",
                    Color = "Сірий",
                    Brand = "Samsonite",
                    StockQuantity = 6
                }
            };

            // Назви категорій
            var categories = new Dictionary<string, string>
            {
                { "suitcases", "Валізи" },
                { "bags", "Сумки" },
                { "backpacks", "Рюкзаки" },
                { "waistbags", "Бананки" },
                { "wallets", "Гаманці" },
                { "accessories", "Аксесуари" }
            };

            // Фільтрація за категорією
            if (!string.IsNullOrWhiteSpace(category))
                products = products
                    .Where(p => p.Category == category)
                    .ToList();

            // Пошук за назвою
            if (!string.IsNullOrWhiteSpace(search))
                products = products
                    .Where(p => p.Name.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

            // Товари зі знижками
            if (sale)
                products = products
                    .Where(p => p.DiscountPercent > 0)
                    .ToList();

            // Фільтрація за ціною
            if (minPrice.HasValue)
                products = products
                    .Where(p => p.Price >= minPrice.Value)
                    .ToList();

            if (maxPrice.HasValue)
                products = products
                    .Where(p => p.Price <= maxPrice.Value)
                    .ToList();

            // Фільтрація за розміром
            if (!string.IsNullOrWhiteSpace(size))
                products = products
                    .Where(p => p.Size == size)
                    .ToList();

            // Фільтрація за матеріалом
            if (!string.IsNullOrWhiteSpace(material))
                products = products
                    .Where(p => p.Material == material)
                    .ToList();

            // Фільтрація за кольором
            if (!string.IsNullOrWhiteSpace(color))
                products = products
                    .Where(p => p.Color == color)
                    .ToList();

            // Фільтрація за брендом
            if (!string.IsNullOrWhiteSpace(brand))
                products = products
                    .Where(p => p.Brand == brand)
                    .ToList();

            // Сортування товарів
            products = sort switch
            {
                "price-asc" => products
                    .OrderBy(p => p.Price)
                    .ToList(),

                "price-desc" => products
                    .OrderByDescending(p => p.Price)
                    .ToList(),

                _ => products
                    .OrderByDescending(p => p.IsPopular)
                    .ThenBy(p => p.Id)
                    .ToList()
            };

            // Передача інформації до сторінки
            ViewBag.CategoryName =
                category != null && categories.ContainsKey(category)
                    ? categories[category]
                    : sale ? "Знижки" : "Каталог товарів";

            ViewBag.Category = category;
            ViewBag.Search = search;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Size = size;
            ViewBag.Material = material;
            ViewBag.Color = color;
            ViewBag.Brand = brand;
            ViewBag.Sort = sort;
            ViewBag.Sale = sale;

            return View(products);
        }
    }
}