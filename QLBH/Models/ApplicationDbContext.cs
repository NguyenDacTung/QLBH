using Microsoft.EntityFrameworkCore;

namespace QLBH.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Khai báo các bảng sẽ xuất hiện trong Database
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Product_Image> Product_Images { get; set; }

        // Cấu hình dữ liệu mẫu (Seed Data) như trong slide image_1358d9.jpg
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasColumnType("decimal(18,2)");

            // 1. Tạo dữ liệu mẫu cho bảng Category
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Điện Thoại" },
                new Category { Id = 2, Name = "Laptop" },
                new Category { Id = 3, Name = "Tablet" }
            );

            // 2. Tạo dữ liệu mẫu cho bảng Product
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "iPhone 13",
                    Price = 19990000m,
                    CategoryId = 1,
                    Description = "Apple iPhone 13"
                }
            );
        }
    }
}
