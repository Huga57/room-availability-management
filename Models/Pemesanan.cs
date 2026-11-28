namespace RoomAvailabilityManagement.Models;

/// <summary>
/// Data satu pemesanan ruangan. Status awal pemesanan adalah
/// "Menunggu Verifikasi" sampai Petugas Sarana menyetujui atau menolaknya.
/// </summary>
public class Pemesanan
{
    public int Id { get; set; }
    public string NamaPeminjam { get; set; } = "";
    public string Keperluan { get; set; } = "";
    public int JumlahPeserta { get; set; }
    public DateTime Mulai { get; set; }
    public DateTime Selesai { get; set; }
    public string Status { get; set; } = StatusPemesanan.Menunggu;

    // Foreign key ke tabel Ruangan.
    public int RuanganId { get; set; }
    public Ruangan? Ruangan { get; set; }

    /// <summary>Lama pemakaian dalam jam.</summary>
    public double DurasiJam => (Selesai - Mulai).TotalHours;

    public override string ToString() =>
        $"{Ruangan?.NamaRuangan} | {Mulai:dd-MM-yyyy HH:mm} - {Selesai:HH:mm} | {Status}";
}

/// <summary>Kemungkinan status sebuah pemesanan.</summary>
public static class StatusPemesanan
{
    public const string Menunggu = "Menunggu Verifikasi";
    public const string Disetujui = "Disetujui";
    public const string Ditolak = "Ditolak";
    public const string Dibatalkan = "Dibatalkan";
}
