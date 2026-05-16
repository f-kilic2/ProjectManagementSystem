using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Models; // Modellerini koyduğun klasörün namespace'i

namespace ProjectManagementSystem.Data
{
    // Standart DbContext yerine IdentityDbContext kullanıyoruz. 
    // "ASP.NET Core Identity" (kullanıcı giriş/çıkış, rol) 
    // mekanizmasının tüm tablolarını (Users, Roles vb.) arka planda otomatik kursun istiyoruz.
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        // Dependency Injection (Bağımlılık Enjeksiyonu) için Constructor yapısı.
        // Bu sayede veritabanı ayarlarını Program.cs üzerinden bu sınıfa gönderebileceğiz.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Veritabanında oluşacak tablolarımız.
        // DbSet ile tanımladığımız her özellik, veritabanında bir tabloya dönüşecek.
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // IdentityDbContext'in kendi ayarlarını (kullanıcı tabloları vb.) ezmemek için 
            // base metodunu mutlaka çağırmak zorundayız. Aksi takdirde Identity çöker.
            base.OnModelCreating(builder);
        }
    }
}