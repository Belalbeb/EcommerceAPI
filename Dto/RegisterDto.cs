using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ecommerce.Dto
{
    public class RegisterDto
    {

        [Required]
        [MaxLength(100)]
        public string userName { get; set; }
        [EmailAddress]
        [Required]
        [MaxLength(100)]
        public string email { get; set; }
        [Required]
        [MaxLength(100)]
        public string password { get; set; }
       
    }
   
}
