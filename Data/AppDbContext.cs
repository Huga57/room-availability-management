using Microsoft.EntityFrameworkCore;
using RoomAvailabilityManagement.Models;

namespace RoomAvailabilityManagement.Data;

/// <summary>
/// Kelas pengatur database. Satu kelas ini mewakili satu file database SQLite
/// (ruangan.db) yang berisi tabel Ruangan dan tabel Pemesanan.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Ruangan> Ruangan => Set<Ruangan>();
    public DbSet<Pemesanan> Pemesanan => Set<Pemesanan>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=ruangan.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relasi satu ruangan ke banyak pemesanan (foreign key RuanganId).
        modelBuilder.Entity<Pemesanan>()
            .HasOne(p => p.Ruangan)
            .WithMany(r => r.DaftarPemesanan)
            .HasForeignKey(p => p.RuanganId)
            .OnDelete(DeleteBehavior.Cascade);

        // Nama ruangan tidak boleh sama.
        modelBuilder.Entity<Ruangan>()
            .HasIndex(r => r.NamaRuangan)
            .IsUnique();
    }
}
