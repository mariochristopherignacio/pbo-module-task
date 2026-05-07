using System;
using System.Collections.Generic;

class Orang
{
    public string Nama { get; set; }
    public int Umur { get; set; }

    public Orang(string nama, int umur)
    {
        Nama = nama;
        Umur = umur;
    }

    public virtual void Aktivitas()
    {
        Console.WriteLine($"[Orang] {Nama} sedang melakukan aktivitas umum.");
    }

    public void InfoOrang()
    {
        Console.WriteLine($"Nama: {Nama}, Umur: {Umur} tahun");
    }
}

class Pasien : Orang
{
    public string Keluhan { get; set; }

    public Pasien(string nama, int umur, string keluhan)
        : base(nama, umur)
    {
        Keluhan = keluhan;
    }

    public void CekKeluhan()
    {
        Console.WriteLine($"[Pasien] {Nama} memiliki keluhan: {Keluhan}");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[Pasien] {Nama} sedang beristirahat dan menunggu pemeriksaan.");
    }
}

class TenagaMedis : Orang
{
    public string Spesialisasi { get; set; }

    public TenagaMedis(string nama, int umur, string spesialisasi)
        : base(nama, umur)
    {
        Spesialisasi = spesialisasi;
    }

    public void CekSpesialis()
    {
        Console.WriteLine($"[TenagaMedis] {Nama} memiliki spesialisasi: {Spesialisasi}");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[TenagaMedis] {Nama} sedang bertugas di rumah sakit.");
    }
}

class Dokter : TenagaMedis
{
    public Dokter(string nama, int umur, string spesialisasi)
        : base(nama, umur, spesialisasi) { }

    public void Diagnosa()
    {
        Console.WriteLine($"[Dokter] Dr. {Nama} sedang mendiagnosa pasien dengan keahlian {Spesialisasi}.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[Dokter] Dr. {Nama} sedang memeriksa dan mendiagnosa pasien.");
    }
}

class Perawat : TenagaMedis
{
    public Perawat(string nama, int umur, string spesialisasi)
        : base(nama, umur, spesialisasi) { }

    public void CekPasien()
    {
        Console.WriteLine($"[Perawat] Perawat {Nama} sedang mengecek kondisi pasien.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[Perawat] Perawat {Nama} sedang merawat dan memantau kondisi pasien.");
    }
}

class PasienAnak : Pasien
{
    public PasienAnak(string nama, int umur, string keluhan)
        : base(nama, umur, keluhan) { }

    public void Menangis()
    {
        Console.WriteLine($"[PasienAnak] {Nama} menangis karena takut.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[PasienAnak] {Nama} sedang bermain sambil menunggu giliran periksa.");
    }
}

class PasienDewasa : Pasien
{
    public PasienDewasa(string nama, int umur, string keluhan)
        : base(nama, umur, keluhan) { }

    public void Konsultasi()
    {
        Console.WriteLine($"[PasienDewasa] {Nama} sedang berkonsultasi dengan dokter.");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"[PasienDewasa] {Nama} sedang membaca buku sambil menunggu antrian.");
    }
}

class RumahSakit
{
    private List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang)
    {
        daftarOrang.Add(orang);
        Console.WriteLine($"  >> {orang.Nama} berhasil ditambahkan ke rumah sakit.");
    }

    public void DaftarOrang()
    {
        Console.WriteLine("\n===== DAFTAR SEMUA ORANG DI RUMAH SAKIT =====");
        foreach (var orang in daftarOrang)
        {
            orang.InfoOrang();
        }
        Console.WriteLine("=============================================");
    }
}

class Program
{
    static void Main(string[] args)
    {
        RumahSakit rs = new RumahSakit();

        Dokter dokter1 = new Dokter("Andi Setiawan", 45, "Kardiologi");
        Dokter dokter2 = new Dokter("Rina Kusuma", 38, "Pediatri");
        Perawat perawat1 = new Perawat("Siti Rahayu", 30, "ICU");
        Perawat perawat2 = new Perawat("Budi Santoso", 27, "UGD");
        PasienAnak anak1 = new PasienAnak("Dito", 7, "Demam tinggi");
        PasienAnak anak2 = new PasienAnak("Lila", 5, "Batuk pilek");
        PasienDewasa dewasa1 = new PasienDewasa("Hendra", 40, "Nyeri dada");
        PasienDewasa dewasa2 = new PasienDewasa("Wati", 55, "Diabetes");

        Console.WriteLine(">>> Mendaftarkan orang ke rumah sakit...");
        rs.TambahOrang(dokter1);
        rs.TambahOrang(dokter2);
        rs.TambahOrang(perawat1);
        rs.TambahOrang(perawat2);
        rs.TambahOrang(anak1);
        rs.TambahOrang(anak2);
        rs.TambahOrang(dewasa1);
        rs.TambahOrang(dewasa2);

        rs.DaftarOrang();

        Console.WriteLine("\n===== DEMONSTRASI POLYMORPHISM =====");
        List<Orang> semuaOrang = new List<Orang>
        {
            dokter1, dokter2, perawat1, perawat2,
            anak1, anak2, dewasa1, dewasa2
        };

        foreach (Orang o in semuaOrang)
        {
            o.Aktivitas();
        }

        Orang orangPolymorphic = new Perawat("Citra Dewi", 29, "Bedah");
        orangPolymorphic.Aktivitas();

        Console.WriteLine("\n===== METHOD KHUSUS =====");
        dokter1.Diagnosa();
        dokter2.Diagnosa();
        perawat1.CekPasien();
        perawat2.CekPasien();
        anak1.Menangis();
        anak2.Menangis();
        dewasa1.Konsultasi();
        dewasa2.Konsultasi();
        dewasa1.CekKeluhan();
        dokter1.CekSpesialis();
    }
}
