
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Таблицы рекламного агентства
        public DbSet<Manager> Managers => Set<Manager>();

        public DbSet<Client> Clients => Set<Client>();

        public DbSet<AdCategory> AdCategories => Set<AdCategory>();

        public DbSet<AdvertisingOrder> AdvertisingOrders
            => Set<AdvertisingOrder>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Связь менеджера с учётной записью
            builder.Entity<Manager>()
                .HasIndex(m => m.UserId)
                .IsUnique();

            builder.Entity<Manager>()
                .HasOne(m => m.User)
                .WithOne()
                .HasForeignKey<Manager>(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь клиента с учётной записью
            builder.Entity<Client>()
                .HasIndex(c => c.UserId)
                .IsUnique();

            builder.Entity<Client>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Client>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь заказа с клиентом
            builder.Entity<AdvertisingOrder>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь заказа с менеджером
            builder.Entity<AdvertisingOrder>()
                .HasOne(o => o.Manager)
                .WithMany(m => m.Orders)
                .HasForeignKey(o => o.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь заказа с категорией рекламы
            builder.Entity<AdvertisingOrder>()
                .HasOne(o => o.AdCategory)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.AdCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
