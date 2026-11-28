namespace RoomAvailabilityManagement.Models;

/// <summary>
/// Kelas dasar untuk semua pengguna aplikasi. Kelas ini tidak dibuat
/// menjadi objek secara langsung, tetapi diturunkan menjadi Peminjam,
/// PetugasSarana, dan Pengelola.
/// </summary>
public abstract class Pengguna
{
    public string Nama { get; }

    protected Pengguna(string nama) => Nama = nama;

    /// <summary>Nama peran yang ditampilkan di layar.</summary>
    public abstract string Peran { get; }

    /// <summary>Setiap turunan wajib menulis sendiri cara menampilkan perannya.</summary>
    public abstract void TampilkanPeran();
}

public class Peminjam : Pengguna
{
    public Peminjam(string nama) : base(nama) { }

    public override string Peran => "Peminjam";

    public override void TampilkanPeran() =>
        Console.WriteLine($"  Login berhasil. Selamat datang, {Nama} ({Peran}).");
}

public class PetugasSarana : Pengguna
{
    public PetugasSarana(string nama) : base(nama) { }

    public override string Peran => "Petugas Sarana";

    public override void TampilkanPeran() =>
        Console.WriteLine($"  Login berhasil. Selamat bekerja, {Nama} ({Peran}).");
}

public class Pengelola : Pengguna
{
    public Pengelola(string nama) : base(nama) { }

    public override string Peran => "Pengelola (Wakasek Sarpras)";

    public override void TampilkanPeran() =>
        Console.WriteLine($"  Login berhasil. Selamat datang, {Nama} ({Peran}).");
}
