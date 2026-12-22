using Microsoft.EntityFrameworkCore;

namespace bai5
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuanLySinhVien.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}
