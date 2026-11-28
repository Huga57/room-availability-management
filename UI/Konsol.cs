using System.Globalization;
using RoomAvailabilityManagement.Models;

namespace RoomAvailabilityManagement.UI;

/// <summary>
/// Kumpulan fungsi bantu untuk menampilkan tulisan dan membaca isian
/// dari keyboard. Semua tampilan aplikasi memakai kelas ini agar
/// bentuk tabel dan pesan selalu sama.
/// </summary>
public static class Konsol
{
    private const int Lebar = 80;

    public static void Garis(char karakter = '=')
        => Console.WriteLine(new string(karakter, Lebar));

    public static void Judul(string teks)
    {
        Console.WriteLine();
        Garis();
        Console.WriteLine("  " + teks.ToUpperInvariant());
        Garis();
    }

    public static void SubJudul(string teks)
    {
        Console.WriteLine();
        Console.WriteLine("  " + teks);
        Console.WriteLine("  " + new string('-', Lebar - 2));
    }

    public static void Info(string teks) => Console.WriteLine("  " + teks);
    public static void Sukses(string teks) => Console.WriteLine("  [OK] " + teks);
    public static void Galat(string teks) => Console.WriteLine("  [!] " + teks);
    public static void Kosong() => Console.WriteLine();

    public static void TekanEnter()
    {
        Console.Write("  Tekan Enter untuk melanjutkan...");
        BacaBaris();
    }

    /// <summary>Membaca satu baris. Jika input habis (misalnya dites otomatis), program ditutup.</summary>
    private static string? BacaBaris()
    {
        var input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine();
            Environment.Exit(0);
        }
        // Saat input dialihkan (bukan diketik langsung), console tidak menampilkan
        // isian yang diketik, jadi isian ditulis ulang agar hasil rekaman tetap terbaca.
        if (Console.IsInputRedirected && input.Length > 0)
        {
            Console.Write(input);
            Console.WriteLine();
        }
        return input;
    }

    // ------------------------------------------------------------ input

    public static string BacaTeks(string label, bool wajib = true)
    {
        while (true)
        {
            Console.Write("  " + label + " : ");
            var input = BacaBaris()?.Trim() ?? "";
            if (input.Length > 0) return input;
            if (!wajib) return "";
            Galat("Isian tidak boleh kosong.");
        }
    }

    public static int BacaAngka(string label, int min, int max)
    {
        while (true)
        {
            Console.Write("  " + label + " : ");
            var input = BacaBaris()?.Trim();
            if (int.TryParse(input, out var nilai) && nilai >= min && nilai <= max)
                return nilai;
            Galat($"Masukkan angka antara {min} sampai {max}.");
        }
    }

    public static DateTime BacaTanggal(string label)
    {
        while (true)
        {
            Console.Write("  " + label + " (dd-MM-yyyy HH:mm) : ");
            var input = BacaBaris()?.Trim();
            if (DateTime.TryParseExact(input, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var nilai))
                return nilai;
            Galat("Format tanggal salah. Contoh yang benar: 20-11-2026 08:00");
        }
    }

    public static bool BacaKonfirmasi(string label)
    {
        Console.Write("  " + label + " (y/n) : ");
        var input = BacaBaris()?.Trim().ToLowerInvariant();
        return input == "y" || input == "ya";
    }

    // ----------------------------------------------------------- tabel

    private static string Rapikan(string teks, int lebar)
    {
        if (teks.Length > lebar) return teks[..(lebar - 3)] + "...";
        return teks.PadRight(lebar);
    }

    public static void TabelRuangan(IEnumerable<Ruangan> daftar)
    {
        Console.WriteLine();
        Console.WriteLine("  " + Rapikan("ID", 4) + Rapikan("Nama Ruangan", 26) +
                          Rapikan("Jenis", 14) + Rapikan("Kapasitas", 10) + "Status");
        Console.WriteLine("  " + new string('-', Lebar - 2));
        foreach (var r in daftar)
            Console.WriteLine("  " + Rapikan(r.Id.ToString(), 4) + Rapikan(r.NamaRuangan, 26) +
                              Rapikan(r.Jenis, 14) + Rapikan(r.Kapasitas + " orang", 10) + r.Status);
        Console.WriteLine("  " + new string('-', Lebar - 2));
    }

    public static void TabelPemesanan(IEnumerable<Pemesanan> daftar)
    {
        Console.WriteLine();
        Console.WriteLine("  " + Rapikan("ID", 4) + Rapikan("Ruangan", 22) + Rapikan("Peminjam", 20) +
                          Rapikan("Mulai", 17) + Rapikan("Selesai", 17) + "Status");
        Console.WriteLine("  " + new string('-', Lebar - 2));
        foreach (var p in daftar)
            Console.WriteLine("  " + Rapikan(p.Id.ToString(), 4) +
                              Rapikan(p.Ruangan?.NamaRuangan ?? "-", 22) +
                              Rapikan(p.NamaPeminjam, 20) +
                              Rapikan(p.Mulai.ToString("dd-MM-yyyy HH:mm"), 17) +
                              Rapikan(p.Selesai.ToString("dd-MM-yyyy HH:mm"), 17) +
                              p.Status);
        Console.WriteLine("  " + new string('-', Lebar - 2));
    }
}
