namespace SupermarketManagementSystem.DTOs
{
    public class ProductReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string CategoryName { get; set; } = string.Empty;// هنرجع اسم القسم بدل الكلاس كله
        public int CategoryId { get; set; }
    }
}