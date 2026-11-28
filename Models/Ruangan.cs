namespace RoomAvailabilityManagement.Models;

/// <summary>
/// Data satu ruangan di sekolah. Setiap objek Ruangan mewakili satu baris
/// pada tabel Ruangan di database.
/// </summary>
public class Ruangan
{
    public int Id { get; set; }
    public string NamaRuangan { get; set; } = "";
    public string Jenis { get; set; } = "";
    public int Kapasitas { get; set; }
    public string Status { get; set; } = StatusRuangan.Aktif;

    // Relasi: satu ruangan bisa memiliki banyak pemesanan.
    public List<Pemesanan> DaftarPemesanan { get; set; } = new();

    public bool Tersedia => Status == StatusRuangan.Aktif;

    public override string ToString() => $"{NamaRuangan} ({Jenis}, {Kapasitas} orang)";
}

/// <summary>Kemungkinan status sebuah ruangan.</summary>
public static class StatusRuangan
{
    public const string Aktif = "Aktif";
    public const string Diblokir = "Diblokir";
}
