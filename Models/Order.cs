namespace SupermarketManagementSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }

        // علاقة: الفاتورة الواحدة فيها أصناف كتير
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
