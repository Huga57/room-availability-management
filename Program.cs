using RoomAvailabilityManagement.Data;
using RoomAvailabilityManagement.Models;
using RoomAvailabilityManagement.Services;
using RoomAvailabilityManagement.UI;

namespace RoomAvailabilityManagement;

/// <summary>
/// Titik masuk aplikasi. Program menampilkan menu login, lalu membuka
/// menu sesuai peran pengguna: Peminjam, Petugas Sarana, atau Pengelola.
/// </summary>
public class Program
{
    private static RuanganService _ruangan = null!;
    private static PemesananService _pemesanan = null!;

    public static void Main()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();          // membuat file ruangan.db + tabel otomatis

        _ruangan = new RuanganService(db);
        _pemesanan = new PemesananService(db);
        _ruangan.PastikanDataAwal();          // mengisi 6 ruangan contoh saat pertama dijalankan

        while (true)
        {
            Konsol.Judul("Room Availability Management");
            Konsol.Info("SMK Telkom Purwokerto - Sistem Pemesanan Ruangan Sekolah");
            Konsol.Kosong();
            Konsol.Info("Silakan login terlebih dahulu.");
            var nama = Konsol.BacaTeks("Nama pengguna");

            Konsol.Kosong();
            Konsol.Info("Pilih peran:");
            Konsol.Info("  1. Peminjam (Siswa/Guru)");
            Konsol.Info("  2. Petugas Sarana");
            Konsol.Info("  3. Pengelola (Wakasek Sarpras)");
            Konsol.Info("  0. Keluar aplikasi");
            var pilihanPeran = Konsol.BacaAngka("Peran", 0, 3);

            if (pilihanPeran == 0)
            {
                Konsol.Kosong();
                Konsol.Info("Terima kasih. Aplikasi ditutup.");
                return;
            }

            Pengguna pengguna = pilihanPeran switch
            {
                1 => new Peminjam(nama),
                2 => new PetugasSarana(nama),
                _ => new Pengelola(nama)
            };

            Konsol.Kosong();
            pengguna.TampilkanPeran();

            switch (pengguna)
            {
                case Peminjam peminjam: MenuPeminjam(peminjam); break;
                case PetugasSarana petugas: MenuPetugas(petugas); break;
                case Pengelola pengelola: MenuPengelola(pengelola); break;
            }
        }
    }

    // ------------------------------------------------------------ PEMINJAM

    private static void MenuPeminjam(Peminjam peminjam)
    {
        while (true)
        {
            Konsol.Judul("Menu Peminjam");
            Konsol.Info("1. Lihat Ketersediaan Ruangan");
            Konsol.Info("2. Pesan Ruangan");
            Konsol.Info("3. Lihat Status Pemesanan");
            Konsol.Info("4. Batalkan Pemesanan");
            Konsol.Info("0. Logout");

            switch (Konsol.BacaAngka("Pilih menu", 0, 4))
            {
                case 1: LihatKetersediaan(); break;
                case 2: PesanRuangan(peminjam); break;
                case 3: LihatStatusPemesanan(peminjam); break;
                case 4: BatalkanPemesanan(peminjam); break;
                case 0: return;
            }
        }
    }

    private static void LihatKetersediaan()
    {
        Konsol.Judul("Ketersediaan Ruangan");
        var daftar = _ruangan.Semua();
        Konsol.TabelRuangan(daftar);

        var tersedia = daftar.Count(r => r.Tersedia);
        Konsol.Info($"Jumlah ruangan: {daftar.Count} | Tersedia: {tersedia} | Diblokir: {daftar.Count - tersedia}");
        Konsol.TekanEnter();
    }

    private static void PesanRuangan(Peminjam peminjam)
    {
        Konsol.Judul("Pesan Ruangan");

        if (!_ruangan.Semua().Any())
        {
            Konsol.Galat("Belum ada data ruangan.");
            Konsol.TekanEnter();
            return;
        }

        Konsol.TabelRuangan(_ruangan.Semua());
        var id = Konsol.BacaAngka("ID ruangan yang dipesan", 1, 9999);
        var ruangan = _ruangan.Cari(id);
        if (ruangan is null)
        {
            Konsol.Galat($"Ruangan dengan ID {id} tidak ditemukan.");
            Konsol.TekanEnter();
            return;
        }

        Console.WriteLine();
        Konsol.Info($"Ruangan dipilih : {ruangan.NamaRuangan} ({ruangan.Jenis}, kapasitas {ruangan.Kapasitas} orang)");

        var keperluan = Konsol.BacaTeks("Keperluan");
        var peserta = Konsol.BacaAngka("Jumlah peserta", 1, ruangan.Kapasitas);
        var mulai = Konsol.BacaTanggal("Waktu mulai");
        var selesai = Konsol.BacaTanggal("Waktu selesai");

        var hasil = _pemesanan.Pesan(ruangan, peminjam.Nama, keperluan, peserta, mulai, selesai);

        Console.WriteLine();
        if (hasil.Berhasil)
        {
            Konsol.Sukses(hasil.Pesan);
            Konsol.TekanEnter();
            return;
        }

        Konsol.Galat(hasil.Pesan);

        if (hasil.Alternatif.Count == 0)
        {
            Konsol.TekanEnter();
            return;
        }

        // Alur extend "Tawarkan Ruangan Alternatif".
        Console.WriteLine();
        Konsol.Info("Ruangan alternatif yang kosong pada waktu tersebut:");
        Konsol.TabelRuangan(hasil.Alternatif);

        var pilih = Konsol.BacaAngka("Pesan salah satu alternatif (masukkan ID, 0 = batal)", 0, 9999);
        if (pilih == 0)
        {
            Konsol.Info("Pemesanan dibatalkan.");
            Konsol.TekanEnter();
            return;
        }

        var alternatif = hasil.Alternatif.FirstOrDefault(r => r.Id == pilih);
        if (alternatif is null)
        {
            Konsol.Galat($"ID {pilih} bukan termasuk ruangan alternatif.");
            Konsol.TekanEnter();
            return;
        }

        var hasilAlternatif = _pemesanan.Pesan(alternatif, peminjam.Nama, keperluan, peserta, mulai, selesai);
        Console.WriteLine();
        if (hasilAlternatif.Berhasil) Konsol.Sukses(hasilAlternatif.Pesan);
        else Konsol.Galat(hasilAlternatif.Pesan);
        Konsol.TekanEnter();
    }

    private static void LihatStatusPemesanan(Peminjam peminjam)
    {
        Konsol.Judul("Status Pemesanan Saya");
        var daftar = _pemesanan.Milik(peminjam.Nama);

        if (daftar.Count == 0)
        {
            Konsol.Info("Anda belum memiliki pemesanan.");
        }
        else
        {
            Konsol.TabelPemesanan(daftar);
            Konsol.Info($"Jumlah pemesanan: {daftar.Count}");
        }
        Konsol.TekanEnter();
    }

    private static void BatalkanPemesanan(Peminjam peminjam)
    {
        Konsol.Judul("Batalkan Pemesanan");
        var daftar = _pemesanan.Milik(peminjam.Nama);

        if (daftar.Count == 0)
        {
            Konsol.Info("Anda belum memiliki pemesanan.");
            Konsol.TekanEnter();
            return;
        }

        Konsol.TabelPemesanan(daftar);
        var id = Konsol.BacaAngka("ID pemesanan yang dibatalkan", 1, 9999);

        if (!Konsol.BacaKonfirmasi($"Yakin membatalkan pemesanan #{id}?"))
        {
            Konsol.Info("Pembatalan tidak dijalankan.");
            Konsol.TekanEnter();
            return;
        }

        var hasil = _pemesanan.Batalkan(id, peminjam.Nama);
        Console.WriteLine();
        if (hasil.Berhasil) Konsol.Sukses(hasil.Pesan);
        else Konsol.Galat(hasil.Pesan);
        Konsol.TekanEnter();
    }

    // ------------------------------------------------------ PETUGAS SARANA

    private static void MenuPetugas(PetugasSarana petugas)
    {
        while (true)
        {
            Konsol.Judul("Menu Petugas Sarana");
            Konsol.Info("1. Verifikasi Pemesanan");
            Konsol.Info("2. Atur Jadwal dan Blokir Ruangan");
            Konsol.Info("3. Kelola Data Ruangan");
            Konsol.Info("4. Lihat Laporan Penggunaan");
            Konsol.Info("0. Logout");

            switch (Konsol.BacaAngka("Pilih menu", 0, 4))
            {
                case 1: VerifikasiPemesanan(); break;
                case 2: AturJadwalDanBlokir(); break;
                case 3: KelolaDataRuangan(); break;
                case 4: TampilkanLaporan(); break;
                case 0: return;
            }
        }
    }

    private static void VerifikasiPemesanan()
    {
        Konsol.Judul("Verifikasi Pemesanan");

        var menunggu = _pemesanan.DenganStatus(StatusPemesanan.Menunggu);
        if (menunggu.Count == 0)
        {
            Konsol.Info("Tidak ada pemesanan yang menunggu verifikasi.");
            Konsol.TekanEnter();
            return;
        }

        Konsol.TabelPemesanan(menunggu);
        var id = Konsol.BacaAngka("ID pemesanan yang diverifikasi", 1, 9999);

        Konsol.Kosong();
        Konsol.Info("1. Setujui");
        Konsol.Info("2. Tolak");
        Konsol.Info("0. Batal");
        var aksi = Konsol.BacaAngka("Pilihan", 0, 2);

        if (aksi == 0)
        {
            Konsol.Info("Verifikasi dibatalkan.");
            Konsol.TekanEnter();
            return;
        }

        var status = aksi == 1 ? StatusPemesanan.Disetujui : StatusPemesanan.Ditolak;
        var hasil = _pemesanan.UbahStatus(id, status);

        Console.WriteLine();
        if (hasil.Berhasil) Konsol.Sukses(hasil.Pesan);
        else Konsol.Galat(hasil.Pesan);
        Konsol.TekanEnter();
    }

    private static void AturJadwalDanBlokir()
    {
        Konsol.Judul("Atur Jadwal dan Blokir Ruangan");
        Konsol.TabelRuangan(_ruangan.Semua());

        var id = Konsol.BacaAngka("ID ruangan", 1, 9999);
        var ruangan = _ruangan.Cari(id);
        if (ruangan is null)
        {
            Konsol.Galat($"Ruangan dengan ID {id} tidak ditemukan.");
            Konsol.TekanEnter();
            return;
        }

        Konsol.Kosong();
        Konsol.Info($"Ruangan : {ruangan.NamaRuangan}");
        Konsol.Info($"Status  : {ruangan.Status}");
        Konsol.Info("1. Blokir ruangan (misalnya sedang diperbaiki)");
        Konsol.Info("2. Aktifkan kembali");
        Konsol.Info("0. Batal");

        var aksi = Konsol.BacaAngka("Pilihan", 0, 2);
        if (aksi == 0)
        {
            Konsol.Info("Perubahan dibatalkan.");
            Konsol.TekanEnter();
            return;
        }

        var statusBaru = aksi == 1 ? StatusRuangan.Diblokir : StatusRuangan.Aktif;
        _ruangan.UbahStatus(ruangan, statusBaru);

        Console.WriteLine();
        Konsol.Sukses($"Status {ruangan.NamaRuangan} sekarang \"{statusBaru}\".");
        Konsol.TekanEnter();
    }

    private static void KelolaDataRuangan()
    {
        while (true)
        {
            Konsol.Judul("Kelola Data Ruangan");
            Konsol.Info("1. Tambah Ruangan");
            Konsol.Info("2. Ubah Ruangan");
            Konsol.Info("3. Hapus Ruangan");
            Konsol.Info("0. Kembali");

            switch (Konsol.BacaAngka("Pilih menu", 0, 3))
            {
                case 1: TambahRuangan(); break;
                case 2: UbahRuangan(); break;
                case 3: HapusRuangan(); break;
                case 0: return;
            }
        }
    }

    private static void TambahRuangan()
    {
        Konsol.Judul("Tambah Ruangan");

        var nama = Konsol.BacaTeks("Nama ruangan");
        if (_ruangan.NamaDipakai(nama))
        {
            Konsol.Galat($"Nama ruangan \"{nama}\" sudah dipakai.");
            Konsol.TekanEnter();
            return;
        }

        var jenis = Konsol.BacaTeks("Jenis (Kelas/Laboratorium/Aula/Rapat)");
        var kapasitas = Konsol.BacaAngka("Kapasitas", 1, 1000);

        var ruangan = _ruangan.Tambah(nama, jenis, kapasitas);
        Console.WriteLine();
        Konsol.Sukses($"Ruangan \"{ruangan.NamaRuangan}\" berhasil ditambahkan dengan ID {ruangan.Id}.");
        Konsol.TekanEnter();
    }

    private static void UbahRuangan()
    {
        Konsol.Judul("Ubah Ruangan");
        Konsol.TabelRuangan(_ruangan.Semua());

        var id = Konsol.BacaAngka("ID ruangan yang diubah", 1, 9999);
        var ruangan = _ruangan.Cari(id);
        if (ruangan is null)
        {
            Konsol.Galat($"Ruangan dengan ID {id} tidak ditemukan.");
            Konsol.TekanEnter();
            return;
        }

        Console.WriteLine();
        var nama = Konsol.BacaTeks($"Nama baru [{ruangan.NamaRuangan}]", wajib: false);
        if (nama.Length > 0)
        {
            if (_ruangan.NamaDipakai(nama, ruangan.Id))
            {
                Konsol.Galat($"Nama ruangan \"{nama}\" sudah dipakai.");
                Konsol.TekanEnter();
                return;
            }
            ruangan.NamaRuangan = nama;
        }

        var jenis = Konsol.BacaTeks($"Jenis baru [{ruangan.Jenis}]", wajib: false);
        if (jenis.Length > 0) ruangan.Jenis = jenis;

        Console.Write($"  Kapasitas baru [{ruangan.Kapasitas}] : ");
        var kapasitas = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(kapasitas) && int.TryParse(kapasitas, out var nilaiKapasitas))
            ruangan.Kapasitas = nilaiKapasitas;

        _ruangan.Simpan();
        Console.WriteLine();
        Konsol.Sukses($"Data ruangan \"{ruangan.NamaRuangan}\" berhasil diubah.");
        Konsol.TekanEnter();
    }

    private static void HapusRuangan()
    {
        Konsol.Judul("Hapus Ruangan");
        Konsol.TabelRuangan(_ruangan.Semua());

        var id = Konsol.BacaAngka("ID ruangan yang dihapus", 1, 9999);
        var ruangan = _ruangan.Cari(id);
        if (ruangan is null)
        {
            Konsol.Galat($"Ruangan dengan ID {id} tidak ditemukan.");
            Konsol.TekanEnter();
            return;
        }

        if (!Konsol.BacaKonfirmasi($"Yakin menghapus \"{ruangan.NamaRuangan}\"?"))
        {
            Konsol.Info("Penghapusan tidak dijalankan.");
            Konsol.TekanEnter();
            return;
        }

        var (berhasil, pesan) = _ruangan.Hapus(ruangan);
        Console.WriteLine();
        if (berhasil) Konsol.Sukses(pesan);
        else Konsol.Galat(pesan);
        Konsol.TekanEnter();
    }

    // ------------------------------------------------------------ PENGELOLA

    private static void MenuPengelola(Pengelola pengelola)
    {
        while (true)
        {
            Konsol.Judul("Menu Pengelola");
            Konsol.Info("1. Lihat Laporan Penggunaan");
            Konsol.Info("0. Logout");

            switch (Konsol.BacaAngka("Pilih menu", 0, 1))
            {
                case 1: TampilkanLaporan(); break;
                case 0: return;
            }
        }
    }

    private static void TampilkanLaporan()
    {
        Konsol.Judul("Laporan Penggunaan Ruangan");

        var laporan = _pemesanan.Laporan();
        var totalJam = laporan.Sum(b => b.TotalJam);

        if (totalJam == 0)
        {
            Konsol.Info("Belum ada pemesanan yang disetujui.");
            Konsol.TekanEnter();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("  " + "Ruangan".PadRight(24) + "Disetujui".PadRight(12) +
                          "Total Jam".PadRight(12) + "Persentase");
        Console.WriteLine("  " + new string('-', 78));

        foreach (var baris in laporan)
        {
            var persen = baris.TotalJam / totalJam * 100;
            var grafik = new string('#', (int)Math.Round(persen / 4));
            Console.WriteLine("  " + baris.Ruangan.NamaRuangan.PadRight(24) +
                              baris.JumlahPemesanan.ToString().PadRight(12) +
                              $"{baris.TotalJam:0.0} jam".PadRight(12) +
                              $"{persen:0.0}%".PadRight(8) + grafik);
        }

        Console.WriteLine("  " + new string('-', 78));
        Konsol.Info($"Total jam pemakaian: {totalJam:0.0} jam dari {laporan.Count} ruangan.");
        Konsol.TekanEnter();
    }
}
