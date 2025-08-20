using DecorVista.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DecorVista.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Tables
        public DbSet<User> tbl_users { get; set; }
        public DbSet<Admin> tbl_admin { get; set; }
        public DbSet<Product> tbl_product { get; set; }
        public DbSet<Category> tbl_category { get; set; }
        public DbSet<DesignerProfile> tbl_designer { get; set; }
        public DbSet<Blogs> tbl_bolg { get; set; }
        public DbSet<Cart> tbl_cart { get; set; }
        public DbSet<Checkout> tbl_checkout { get; set; }
        public DbSet<Roles> roles { get; set; }
        public DbSet<Wishlist> tbl_wishlist { get; set; }
        public DbSet<Portfolio> tbl_portfolio { get; set; }
        //public DbSet<Review> tbl_review { get; set; }
        public DbSet<Appointment> tbl_appointments { get; set; }
        public DbSet<Availability> tbl_availibilty { get; set; }
        public DbSet<FavoriteImage> tbl_favoriteimage { get; set; }
        public DbSet<InspirationImage> tbl_inspirationimage { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Client relationship
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Client)
                .WithMany(u => u.ClientAppointments)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Designer relationship
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Designer)
                .WithMany(u => u.DesignerAppointments)
                .HasForeignKey(a => a.DesignerId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
