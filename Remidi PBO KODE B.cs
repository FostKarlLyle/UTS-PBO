using System;

abstract class PesananKopi
{
    private string namaPelanggan;
    private int nomorAntrian;
    private string menuKopi;

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public int NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    public PesananKopi(string namaPelanggan, int nomorAntrian, string menuKopi)
    {
        NamaPelanggan = namaPelanggan;
        NomorAntrian = nomorAntrian;
        MenuKopi = menuKopi;
    }

    public void TampilInfo()
    {
        Console.WriteLine("Nama Pelanggan : " + NamaPelanggan);
        Console.WriteLine("Nomor Antrian  : " + NomorAntrian);
        Console.WriteLine("Menu Kopi      : " + MenuKopi);
    }

    public abstract double HitungTotalBayar();
}

class PesananDineIn : PesananKopi
{
    public int JumlahCup { get; set; }
    public double HargaPerCup { get; set; }

    public PesananDineIn(
        string namaPelanggan,
        int nomorAntrian,
        string menuKopi,
        int jumlahCup,
        double hargaPerCup)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        JumlahCup = jumlahCup;
        HargaPerCup = hargaPerCup;
    }

    public override double HitungTotalBayar()
    {
        return JumlahCup * HargaPerCup;
    }
}

class PesananTakeAway : PesananKopi
{
    public int JumlahCup { get; set; }
    public double HargaPerCup { get; set; }
    public double BiayaKemasan { get; set; }

    public PesananTakeAway(
        string namaPelanggan,
        int nomorAntrian,
        string menuKopi,
        int jumlahCup,
        double hargaPerCup,
        double biayaKemasan)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        JumlahCup = jumlahCup;
        HargaPerCup = hargaPerCup;
        BiayaKemasan = biayaKemasan;
    }

    public override double HitungTotalBayar()
    {
        return (JumlahCup * HargaPerCup) + BiayaKemasan;
    }
}

 class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PESANAN DINE IN ===");
        PesananKopi dineIn = new PesananDineIn(
            "Budi",
            1,
            "Cappuccino",
            2,
            25000);

        dineIn.TampilInfo();
        Console.WriteLine("Total Bayar : Rp " + dineIn.HitungTotalBayar());

        Console.WriteLine();

        Console.WriteLine("=== PESANAN TAKE AWAY ===");
        PesananKopi takeAway = new PesananTakeAway(
            "Siti",
            2,
            "Latte",
            3,
            22000,
            5000);

        takeAway.TampilInfo();
        Console.WriteLine("Total Bayar : Rp " + takeAway.HitungTotalBayar());

        Console.ReadKey();
    }
}




