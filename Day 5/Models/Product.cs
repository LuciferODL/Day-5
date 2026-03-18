using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day_5.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        [StringLength(50,ErrorMessage ="...")]
        public string? ProductName { get; set; }
        [Range(0.01,10000,ErrorMessage = "Price must be between 0.01 and 10000")]
        public decimal Price { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        //Navigation property
        public Category? Category { get; set; }
    }
}
