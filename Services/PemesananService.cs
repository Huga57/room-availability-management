using Microsoft.EntityFrameworkCore;
using RoomAvailabilityManagement.Data;
using RoomAvailabilityManagement.Models;

namespace RoomAvailabilityManagement.Services;

/// <summary>Hasil dari sebuah proses pemesanan.</summary>
public record HasilPemesanan(bool Berhasil, string Pesan, List<Ruangan> Alternatif)
{
    public static HasilPemesanan Sukses(string pesan) => new(true, pesan, new List<Ruangan>());
    public static HasilPemesanan Gagal(string pesan, List<Ruangan>? alternatif = null) =>
        new(false, pesan, alternatif ?? new List<Ruangan>());
}

/// <summary>Satu baris laporan penggunaan ruangan.</summary>
public record LaporanBaris(Ruangan Ruangan, int JumlahPemesanan, double TotalJam);

/// <summary>
/// Kelas layanan untuk pemesanan ruangan. Di sinilah aturan
/// "Cek Ketersediaan Ruangan" (bentrok jadwal) dan
/// "Tawarkan Ruangan Alternatif" dijalankan.
/// </summary>
public class PemesananService
{
    private readonly AppDbContext _db;

    public PemesananService(AppDbContext db) => _db = db;

    public List<Pemesanan> Semua() =>
        _db.Pemesanan.Include(p => p.Ruangan)
            .OrderByDescending(p => p.Mulai)
            .ToList();

    public List<Pemesanan> Milik(string namaPeminjam) =>
        _db.Pemesanan.Include(p => p.Ruangan)
            .Where(p => p.NamaPeminjam == namaPeminjam)
            .OrderByDescending(p => p.Mulai)
            .ToList();

    public List<Pemesanan> DenganStatus(string status) =>
        _db.Pemesanan.Include(p => p.Ruangan)
            .Where(p => p.Status == status)
            .OrderBy(p => p.Mulai)
            .ToList();

    public Pemesanan? Cari(int id) =>
        _db.Pemesanan.Include(p => p.Ruangan).FirstOrDefault(p => p.Id == id);

    /// <summary>
    /// Memeriksa apakah ruangan sudah dipakai pada rentang waktu tertentu.
    /// Pemesanan yang dibatalkan atau ditolak tidak dihitung.
    /// </summary>
    public bool Bentrok(int ruanganId, DateTime mulai, DateTime selesai, int kecualiId = 0) =>
        _db.Pemesanan.Any(p => p.RuanganId == ruanganId &&
                               p.Id != kecualiId &&
                               (p.Status == StatusPemesanan.Menunggu ||
                                p.Status == StatusPemesanan.Disetujui) &&
                               mulai < p.Selesai && selesai > p.Mulai);

    /// <summary>
    /// Mencari ruangan lain yang kosong pada waktu yang diminta, dengan
    /// kapasitas cukup. Ruangan dengan jenis yang sama didahulukan.
    /// </summary>
    public List<Ruangan> CariAlternatif(Ruangan diminta, int jumlahPeserta, DateTime mulai, DateTime selesai) =>
        _db.Ruangan
            .Where(r => r.Id != diminta.Id &&
                        r.Status == StatusRuangan.Aktif &&
                        r.Kapasitas >= jumlahPeserta)
            .ToList()
            .Where(r => !Bentrok(r.Id, mulai, selesai))
            .OrderBy(r => r.Jenis == diminta.Jenis ? 0 : 1)
            .ThenBy(r => r.Kapasitas)
            .ToList();

    /// <summary>Menyimpan pemesanan baru setelah semua pemeriksaan lolos.</summary>
    public HasilPemesanan Pesan(Ruangan ruangan, string namaPeminjam, string keperluan,
                                int jumlahPeserta, DateTime mulai, DateTime selesai)
    {
        if (!ruangan.Tersedia)
            return HasilPemesanan.Gagal($"Ruangan \"{ruangan.NamaRuangan}\" sedang diblokir.");

        if (selesai <= mulai)
            return HasilPemesanan.Gagal("Waktu selesai harus setelah waktu mulai.");

        if (jumlahPeserta > ruangan.Kapasitas)
            return HasilPemesanan.Gagal(
                $"Jumlah peserta melebihi kapasitas. Kapasitas maksimum {ruangan.NamaRuangan} adalah " +
                $"{ruangan.Kapasitas} orang.",
                CariAlternatif(ruangan, jumlahPeserta, mulai, selesai));

        if (Bentrok(ruangan.Id, mulai, selesai))
            return HasilPemesanan.Gagal(
                $"Ruangan \"{ruangan.NamaRuangan}\" sudah dipakai pada " +
                $"{mulai:dd-MM-yyyy HH:mm} - {selesai:HH:mm}.",
                CariAlternatif(ruangan, jumlahPeserta, mulai, selesai));

        var pemesanan = new Pemesanan
        {
            RuanganId = ruangan.Id,
            NamaPeminjam = namaPeminjam,
            Keperluan = keperluan,
            JumlahPeserta = jumlahPeserta,
            Mulai = mulai,
            Selesai = selesai,
            Status = StatusPemesanan.Menunggu
        };
        _db.Pemesanan.Add(pemesanan);
        _db.SaveChanges();

        return HasilPemesanan.Sukses(
            $"Pemesanan #{pemesanan.Id} tersimpan dengan status \"{StatusPemesanan.Menunggu}\".");
    }

    /// <summary>Mengubah status pemesanan (dipakai Petugas Sarana).</summary>
    public HasilPemesanan UbahStatus(int id, string status)
    {
        var pemesanan = Cari(id);
        if (pemesanan is null)
            return HasilPemesanan.Gagal($"Pemesanan dengan ID {id} tidak ditemukan.");

        pemesanan.Status = status;
        _db.SaveChanges();
        return HasilPemesanan.Sukses($"Pemesanan #{id} sekarang berstatus \"{status}\".");
    }

    /// <summary>Peminjam membatalkan pemesanannya sendiri.</summary>
    public HasilPemesanan Batalkan(int id, string namaPeminjam)
    {
        var pemesanan = Cari(id);
        if (pemesanan is null)
            return HasilPemesanan.Gagal($"Pemesanan dengan ID {id} tidak ditemukan.");

        if (pemesanan.NamaPeminjam != namaPeminjam)
            return HasilPemesanan.Gagal("Pemesanan ini bukan milik Anda.");

        if (pemesanan.Status == StatusPemesanan.Dibatalkan)
            return HasilPemesanan.Gagal("Pemesanan tersebut sudah dibatalkan.");

        pemesanan.Status = StatusPemesanan.Dibatalkan;
        _db.SaveChanges();
        return HasilPemesanan.Sukses($"Pemesanan #{id} berhasil dibatalkan.");
    }

    /// <summary>Menghitung pemakaian setiap ruangan untuk laporan Pengelola.</summary>
    public List<LaporanBaris> Laporan()
    {
        var pemesanan = _db.Pemesanan
            .Include(p => p.Ruangan)
            .Where(p => p.Status == StatusPemesanan.Disetujui)
            .ToList();

        return _db.Ruangan
            .OrderBy(r => r.NamaRuangan)
            .ToList()
            .Select(r =>
            {
                var milikRuangan = pemesanan.Where(p => p.RuanganId == r.Id).ToList();
                return new LaporanBaris(r, milikRuangan.Count, milikRuangan.Sum(p => p.DurasiJam));
            })
            .OrderByDescending(b => b.TotalJam)
            .ToList();
    }
}
