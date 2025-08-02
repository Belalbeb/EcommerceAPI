using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } 

        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public List<CartItem> Products { get; set; }
    }
}
