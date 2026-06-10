using System;
using System.Collections.Generic;

public interface ITiket
{
    double HitungTotalTiket(int jumlahTiket);
}

public abstract class TiketWisata : ITiket
{
    public string NamaPengunjung { get; private set; }
    public string IdTiket { get; private set; }
    public string WahanaUtama { get; private set; }

    public TiketWisata(string nama, string id, string wahana)
    {
        NamaPengunjung = nama;
        IdTiket = id;
        WahanaUtama = wahana;
    }

    public void TampilInfo()
    {
        Console.WriteLine("Pengunjung: " + NamaPengunjung + " | Tiket: " + IdTiket + " | Wahana: " + WahanaUtama);
    }

    public abstract double HitungTotalTiket(int jumlahTiket);
}

public class TiketWeekday : TiketWisata
{
    public double HargaMasuk { get; private set; }

    public TiketWeekday(string nama, string id, string wahana, double harga)
        : base(nama, id, wahana)
    {
        HargaMasuk = harga;
    }

    public override double HitungTotalTiket(int jumlah)
    {
        return jumlah * HargaMasuk;
    }
}

public class TiketWeekend : TiketWisata
{
    public double HargaMasuk { get; private set; }
    public double BiayaTerusanWahana { get; private set; }

    public TiketWeekend(string nama, string id, string wahana, double harga, double terusan)
        : base(nama, id, wahana)
    {
        HargaMasuk = harga;
        BiayaTerusanWahana = terusan;
    }

    public override double HitungTotalTiket(int jumlah)
    {
        return (jumlah * HargaMasuk) + BiayaTerusanWahana;
    }
}

public class RiwayatKunjungan
{
    public string JenisTiket { get; private set; }
    public int JumlahTiket { get; private set; }
    public string TanggalKunjungan { get; private set; }

    public RiwayatKunjungan(string jenis, int jumlah, string tanggal)
    {
        JenisTiket = jenis;
        JumlahTiket = jumlah;
        TanggalKunjungan = tanggal;
    }
}

public class OOPPark
{
    public string NamaPark { get; private set; }
    private List<RiwayatKunjungan> daftarRiwayat = new List<RiwayatKunjungan>();

    public OOPPark(string nama)
    {
        NamaPark = nama;
    }

    public void TambahKunjungan(TiketWisata tiket, int jumlah, string tanggal)
    {
        string jenis = tiket is TiketWeekday ? "Weekday" : "Weekend";
        daftarRiwayat.Add(new RiwayatKunjungan(jenis, jumlah, tanggal));
    }

    public void CetakRiwayat()
    {
        for (int i = 0; i < daftarRiwayat.Count; i++)
        {
            RiwayatKunjungan r = daftarRiwayat[i];
            Console.WriteLine((i + 1) + ". " + r.JenisTiket + " | " + r.JumlahTiket + " tiket | " + r.TanggalKunjungan);
        }
    }
}

class Program
{
    static void Main()
    {
        OOPPark park = new OOPPark("OOPPark");

        TiketWeekend tiket = new TiketWeekend("Feri", "TW001", "Roller Coaster", 50000, 25000);

        tiket.TampilInfo();
        Console.WriteLine("Total Tiket: Rp " + tiket.HitungTotalTiket(4));

        park.TambahKunjungan(tiket, 4, "18-10-2025");
        park.CetakRiwayat();
    }
}
