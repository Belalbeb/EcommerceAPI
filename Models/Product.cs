using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string Image { get; set; }


        public double Rate { get; set; }

        public int Count { get; set; }
    }
}
