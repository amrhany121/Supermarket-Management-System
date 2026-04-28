namespace SupermarketManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // علاقة: القسم الواحد فيه منتجات كتير (One-to-Many)
        public List<Product> Products { get; set; } = new List<Product>();
    }
}