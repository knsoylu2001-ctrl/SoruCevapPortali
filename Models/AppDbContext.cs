using Microsoft.EntityFrameworkCore;

namespace SoruCevapPortali.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cascade delete çakışmalarını önle
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.User)
                .WithMany(u => u.Answers)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.User)
                .WithMany(u => u.Questions)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Örnek Başlangıç Verileri (Seed Data)
            var seedDate = new DateTime(2026, 11, 29, 10, 0, 0);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FullName = "Sistem Yöneticisi", Username = "admin", Email = "admin@portal.com", Password = "123", Role = "Admin", IsActive = true, CreatedDate = seedDate },
                new User { Id = 2, FullName = "Ahmet Yılmaz", Username = "ahmet", Email = "ahmet@portal.com", Password = "123", Role = "User", IsActive = true, CreatedDate = seedDate }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "C# ve .NET", Description = ".NET Core, ASP.NET MVC ve Entity Framework soruları", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 2, Name = "Veritabanı ve SQL", Description = "SQL Server, sorgu optimizasyonu ve tasarım", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 3, Name = "Web Tasarım", Description = "HTML, CSS, Bootstrap ve JavaScript", IsActive = true, CreatedDate = seedDate }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Title = "ASP.NET Core MVC'de Repository Pattern neden kullanılır?", Content = "Projelerde doğrudan DbContext yerine Repository katmanı eklemenin avantajları nelerdir?", CategoryId = 1, UserId = 2, ViewCount = 42, IsActive = true, CreatedDate = seedDate },
                new Question { Id = 2, Title = "EF Core Code-First Migration hatası nasıl çözülür?", Content = "Add-Migration komutunu çalıştırdığımda veritabanı bağlantı hatası alıyorum.", CategoryId = 2, UserId = 2, ViewCount = 19, IsActive = true, CreatedDate = seedDate }
            );

            modelBuilder.Entity<Answer>().HasData(
                new Answer { Id = 1, Content = "Kod tekrarını önler, veritabanı işlemlerini tek bir merkezde toplar ve test edilebilirliği artırır.", QuestionId = 1, UserId = 1, IsAccepted = true, IsActive = true, CreatedDate = seedDate },
                new Answer { Id = 2, Content = "appsettings.json içindeki ConnectionString bilgisinin ve LocalDB servisinin çalıştığından emin olmalısınız.", QuestionId = 2, UserId = 1, IsAccepted = false, IsActive = true, CreatedDate = seedDate }
            );
        }
    }
}
