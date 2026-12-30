using Microsoft.EntityFrameworkCore;
using WebAPI_Demo.Models;

namespace WebAPI_Demo.Data
{
    // 0. DbContext 代表是「資料庫」的意思 
    public class ApplicationDbContext: DbContext
    {
        // 4. 這邊要要告訴 ApplicationDbContext.cs 「資料庫的連線字串」從哪裡來
        public ApplicationDbContext(DbContextOptions options): base(options)
        {

        }

        // 1. DbSet 意指是一張 Table, 並吃<Shirt>泛型
        public DbSet<Shirt> Shirts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 3. Data Seeding - 正在處理這張襯衫 Table 並使用泛型, 也被稱為實體
            modelBuilder.Entity<Shirt>().HasData(
                new Shirt { ShirtId = 1, Brand = "NIKE", Color = "藍", Gender = "男", Price = 799, Size = 7 },
                new Shirt { ShirtId = 2, Brand = "ADIDAS", Color = "黑", Gender = "女", Price = 599, Size = 7 },
                new Shirt { ShirtId = 3, Brand = "UNDERARMOR", Color = "綠", Gender = "男", Price = 1199, Size = 8 },
                new Shirt { ShirtId = 4, Brand = "PUMA", Color = "白", Gender = "女", Price = 499, Size = 6 }
            );
        }
    }
}
