using System.Data.Entity;
using tsts_22_commerce.Models;

namespace tsts_22_commerce.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext() : base("name=InventoryDb") { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category -> Products (один-ко-многим)
            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .WillCascadeOnDelete(true);

            // Product -> Movements (один-ко-многим)
            modelBuilder.Entity<StockMovement>()
                .HasRequired(m => m.Product)
                .WithMany(p => p.Movements)
                .HasForeignKey(m => m.ProductId)
                .WillCascadeOnDelete(true);

            // User -> Movements (один-ко-многим, необязательный)
            modelBuilder.Entity<StockMovement>()
                .HasOptional(m => m.User)
                .WithMany(u => u.Movements)
                .HasForeignKey(m => m.UserId)
                .WillCascadeOnDelete(false);

            // Уникальный индекс на SKU
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();
        }
    }
}
