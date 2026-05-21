using Microsoft.EntityFrameworkCore;
using RequestSystem.Entity.Entities;

namespace RequestSystem.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Fen İşleri", Description = "Yol, asfalt, su işleri" },
                new Department { Id = 2, Name = "Park Bahçe", Description = "Peyzaj, park düzenleme" },
                new Department { Id = 3, Name = "Temizlik İşleri", Description = "Çöp toplama, sokak temizliği" }
            );
        }
    }
}