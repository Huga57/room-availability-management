using RoomAvailabilityManagement.Data;
using RoomAvailabilityManagement.Models;

namespace RoomAvailabilityManagement.Services;

/// <summary>
/// Kelas layanan untuk mengelola data ruangan (tambah, lihat, ubah,
/// hapus, dan blokir). Semua aturan tentang ruangan ditulis di sini,
/// sehingga menu tidak perlu tahu cara menyimpan ke database.
/// </summary>
public class RuanganService
{
    private readonly AppDbContext _db;

    public RuanganService(AppDbContext db) => _db = db;

    public List<Ruangan> Semua() =>
        _db.Ruangan.OrderBy(r => r.Jenis).ThenBy(r => r.NamaRuangan).ToList();

    public Ruangan? Cari(int id) => _db.Ruangan.FirstOrDefault(r => r.Id == id);

    public bool NamaDipakai(string nama, int kecualiId = 0) =>
        _db.Ruangan.Any(r => r.NamaRuangan.ToLower() == nama.ToLower() && r.Id != kecualiId);

    public Ruangan Tambah(string nama, string jenis, int kapasitas)
    {
        var ruangan = new Ruangan
        {
            NamaRuangan = nama,
            Jenis = jenis,
            Kapasitas = kapasitas,
            Status = StatusRuangan.Aktif
        };
        _db.Ruangan.Add(ruangan);
        _db.SaveChanges();
        return ruangan;
    }

    public void Simpan() => _db.SaveChanges();

    /// <summary>Blokir ruangan (misalnya sedang diperbaiki) atau aktifkan kembali.</summary>
    public void UbahStatus(Ruangan ruangan, string status)
    {
        ruangan.Status = status;
        _db.SaveChanges();
    }

    /// <summary>
    /// Menghapus ruangan. Ruangan yang masih punya pemesanan menunggu atau
    /// disetujui tidak boleh dihapus agar data pemesanan tidak ikut hilang.
    /// </summary>
    public (bool berhasil, string pesan) Hapus(Ruangan ruangan)
    {
        var masihDipakai = _db.Pemesanan.Any(p => p.RuanganId == ruangan.Id &&
                                                 (p.Status == StatusPemesanan.Menunggu ||
                                                  p.Status == StatusPemesanan.Disetujui));
        if (masihDipakai)
            return (false, "Ruangan masih memiliki pemesanan aktif. Batalkan pemesanan tersebut lebih dulu.");

        _db.Ruangan.Remove(ruangan);
        _db.SaveChanges();
        return (true, $"Ruangan \"{ruangan.NamaRuangan}\" berhasil dihapus.");
    }

    /// <summary>Mengisi data awal supaya aplikasi langsung bisa dicoba.</summary>
    public void PastikanDataAwal()
    {
        if (_db.Ruangan.Any()) return;

        _db.Ruangan.AddRange(
            new Ruangan { NamaRuangan = "Ruang XI PPLG 4", Jenis = "Kelas", Kapasitas = 36 },
            new Ruangan { NamaRuangan = "Lab Komputer 1", Jenis = "Laboratorium", Kapasitas = 32 },
            new Ruangan { NamaRuangan = "Lab Komputer 2", Jenis = "Laboratorium", Kapasitas = 32 },
            new Ruangan { NamaRuangan = "Aula Sekolah", Jenis = "Aula", Kapasitas = 200 },
            new Ruangan { NamaRuangan = "Ruang Rapat", Jenis = "Rapat", Kapasitas = 20 },
            new Ruangan { NamaRuangan = "Ruang Multimedia", Jenis = "Laboratorium", Kapasitas = 40 });

        _db.SaveChanges();
    }
}
