using System.ComponentModel.DataAnnotations;

namespace ecommerce.Dto
{
    public class AddProductDto
    {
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
