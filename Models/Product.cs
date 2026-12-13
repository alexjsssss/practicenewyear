namespace sakvoyage.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Category { get; set; } = "";

        public string Description { get; set; } = "";

        public string Brand { get; set; } = "";

        public string Material { get; set; } = "";

        public string Size { get; set; } = "";

        public string Color { get; set; } = "";

        public string Article { get; set; } = "";

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public string ImageUrl { get; set; } = "";

        public int StockQuantity { get; set; }

        public bool IsNew { get; set; }

        public bool IsPopular { get; set; }

        // Розрахунок відсотка знижки
        public int DiscountPercent =>
            OldPrice.HasValue && OldPrice.Value > Price
                ? (int)Math.Round(
                    (OldPrice.Value - Price) / OldPrice.Value * 100)
                : 0;
    }
}