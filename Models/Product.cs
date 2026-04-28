namespace SupermarketManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        // ربط المنتج بالقسم
        public int CategoryId { get; set; }
        public Category? Category { get; set; } = null!;
    }
}