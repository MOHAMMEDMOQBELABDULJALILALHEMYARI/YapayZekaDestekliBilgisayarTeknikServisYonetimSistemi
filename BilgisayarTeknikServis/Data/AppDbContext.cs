using BilgisayarTeknikServis.Entities;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace BilgisayarTeknikServis.Data
{
    // Entity Framework Core veritabani baglanti ve tablo yonetim sinifi
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<ServiceTicket> ServiceTickets { get; set; }
        public DbSet<TicketSparePart> TicketSpareParts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLite veritabani dosyasini uygulama klasorunde olustur
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TeknikServis.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TicketSparePart icin bilesik birincil anahtar (Composite Key) tanimi
            modelBuilder.Entity<TicketSparePart>()
                .HasKey(tsp => new { tsp.ServiceTicketId, tsp.SparePartId });

            modelBuilder.Entity<TicketSparePart>()
                .HasOne(tsp => tsp.ServiceTicket)
                .WithMany(t => t.TicketSpareParts)
                .HasForeignKey(tsp => tsp.ServiceTicketId);

            modelBuilder.Entity<TicketSparePart>()
                .HasOne(tsp => tsp.SparePart)
                .WithMany(sp => sp.TicketSpareParts)
                .HasForeignKey(tsp => tsp.SparePartId);
        }
    }
}
