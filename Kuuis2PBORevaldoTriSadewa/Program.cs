// 1. Encapsulation

using System;

public class PesananTransportasi
{
    private string namaPenumpang { get; set; }

    private int idPesanan;

    public int IdPesanan
    {
        get { return idPesanan; }
        set { idPesanan = value; }
    }

    private string lokasiTujuan { get; set; }
    public PesananTransportasi(string lokasiTujuan, int idPesanan, string namaPenumpang)
    {
        this.lokasiTujuan = lokasiTujuan;
        this.idPesanan = idPesanan;
        this.namaPenumpang = namaPenumpang;

    }

    public PesananTransportasi()
    {
    }


    //buat method tampilkaninfo
    public void tampilkanInfo(PesananTransportasi pesananTransportasi)
    {
        Console.WriteLine($"nama Penumpang: {namaPenumpang}");
        Console.WriteLine($"ID Pesanan: {idPesanan}");
        Console.WriteLine($"Lokasi Tujuan: {lokasiTujuan}");

    }
    public int HitungTarif(PesananTransportasi pesananTransportasi)
    {
            int jarakKM = 0;
            int tarifPerKm = 0;
            int total = jarakKM * tarifPerKm;
            return total;
    }


    public class LayananMotor : PesananTransportasi
    {
        public int tarifPerKm { get; set; }
        public LayananMotor(int tarifPerKm, string lokasiTujuan, int idPesanan, string namaPenumpang) : base(lokasiTujuan, idPesanan, namaPenumpang)
        {
            this.tarifPerKm = tarifPerKm;
        }
    }
     public int HitungTarif(LayananMotor layananMotor)
    {
        {
    
            int jarakKM = 0;
            int tarifPerKm = 0;
            int total = jarakKM * tarifPerKm;
            return total;
            
        }
     
    }
    public class LayananMobil : PesananTransportasi
    {
        public int tarifPerKmMobil;
        public int biayaTol;

        public LayananMobil(int tarifPerKmMobil, int biayaTol, int idPesanan, string namaPenumpang, string lokasiTujuan) : base(lokasiTujuan, idPesanan, namaPenumpang)
        {
            this.tarifPerKmMobil = tarifPerKmMobil;
        }
        public int hitungTarif(PesananTransportasi pesananTransportasi)
        {
    
            int jarakKM = 0;
            int tarifPerKm = 0;
            int total = (jarakKM * tarifPerKm) + biayaTol;
            return total;
        }
    }
}
class program
{
    static void Main(string[] args)
    {
        PesananTransportasi pesananTransportasi = new PesananTransportasi();
        PesananTransportasi nmobj = new PesananTransportasi("Jember", 002, "Revaldo");
        Console.WriteLine(nmobj);
    }

}




