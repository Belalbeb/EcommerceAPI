using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ecommerce.Models
{
    public class EcommContext:IdentityDbContext<ApplicationUser>
    {
        public DbSet<Product> product { set; get; }
        public DbSet<Cart> Cart { set; get; }
        public DbSet<CartItem> CartItem { set; get; }

        public EcommContext():base()
        {
                
        }
        public EcommContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
                
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
             optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=Ecommerce; Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
