namespace Day_5.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        //Navigation property
        public List<Product>? Products { get; set; }
    }
}
