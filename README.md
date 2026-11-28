# Room Availability Management (C# Console + SQLite)

Aplikasi pendataan dan pemesanan ruangan sekolah berbasis teks (Command Line Interface)
untuk tugas PSAS MK2. Dibuat dengan **C# (.NET 8)**, **Entity Framework Core**, dan
**SQLite**.

## Cara menjalankan di Visual Studio 2022

1. Buka `RoomAvailabilityManagement.sln` (klik dua kali, atau File > Open > Project/Solution).
2. Tunggu **Restore NuGet** selesai (butuh internet sekali saja). Paket
   `Microsoft.EntityFrameworkCore.Sqlite` akan diunduh otomatis.
3. Tekan **F5** (atau Ctrl+F5) untuk menjalankan.

> Tidak perlu memasang SQLite secara terpisah. Pustaka SQLite sudah ikut di dalam
> paket NuGet, dan file database `ruangan.db` dibuat otomatis saat aplikasi pertama
> kali dijalankan.

## Cara menjalankan lewat terminal

```
dotnet run
```

## Akun / peran

Login hanya meminta nama dan peran (belum memakai kata sandi):

| Pilihan | Peran | Menu |
|---|---|---|
| 1 | Peminjam (Siswa/Guru) | Lihat ketersediaan, pesan ruangan, lihat status, batalkan |
| 2 | Petugas Sarana | Verifikasi pemesanan, blokir ruangan, kelola data ruangan, laporan |
| 3 | Pengelola (Wakasek Sarpras) | Laporan penggunaan ruangan |

## Struktur program

```
Program.cs                    menu login dan menu tiap peran
Models/Ruangan.cs             class Ruangan + StatusRuangan
Models/Pemesanan.cs           class Pemesanan + StatusPemesanan
Models/Pengguna.cs            abstract Pengguna, Peminjam, PetugasSarana, Pengelola
Data/AppDbContext.cs          koneksi database, tabel, relasi, index
Services/RuanganService.cs    tambah/ubah/hapus/blokir ruangan
Services/PemesananService.cs  cek bentrok, ruangan alternatif, verifikasi, laporan
UI/Konsol.cs                  tampilan tabel dan pembacaan isian
```

## Aturan penting

- Pemesanan baru berstatus **Menunggu Verifikasi** dan harus disetujui Petugas Sarana.
- Sistem menolak pemesanan jika jadwal bentrok (pemesanan berstatus Menunggu atau
  Disetujui pada jam yang sama) dan menawarkan ruangan alternatif yang masih kosong.
- Jumlah peserta tidak boleh melebihi kapasitas ruangan.
- Ruangan yang masih memiliki pemesanan aktif tidak dapat dihapus.
- Laporan penggunaan hanya menghitung pemesanan yang sudah **Disetujui**.

## Database

File `ruangan.db` berisi dua tabel:

| Tabel | Kolom |
|---|---|
| Ruangan | Id, NamaRuangan, Jenis, Kapasitas, Status |
| Pemesanan | Id, NamaPeminjam, Keperluan, JumlahPeserta, Mulai, Selesai, Status, RuanganId |

`RuanganId` adalah foreign key ke `Ruangan.Id` dengan aturan hapus Cascade.
Hapus file `ruangan.db` jika ingin memulai dari data kosong; aplikasi akan membuat
ulang tabel dan mengisi enam ruangan contoh.
