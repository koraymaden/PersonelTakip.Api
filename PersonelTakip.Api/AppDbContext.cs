using Microsoft.EntityFrameworkCore;
using PersonelTakip.Api.Models;

namespace PersonelTakip.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Personel> Personeller { get; set; }
        public DbSet<GirisCikis> GirisCikislari { get; set; } // EKLENDİ
    }
}
