using System;
using System.Collections.Generic;

// Özel Hata
class KuantumCokusuException : Exception
{
    public KuantumCokusuException(string id)
        : base($"Kuantum çöküşü! Patlayan nesne ID: {id}") { }
}

// Tehlikeli nesneler için interface
interface IKritik
{
    void AcilDurumSogutmasi();
}

// Abstract sınıf
abstract class KuantumNesnesi
{
    public string ID;
    private double stabilite;
    public double Stabilite
    {
        get { return stabilite; }
        set
        {
            if (value < 0 || value > 100) stabilite = Math.Max(0, Math.Min(100, value));
            else stabilite = value;
        }
    }
    public int TehlikeSeviyesi;

    public KuantumNesnesi(string id, double stab, int tehlike)
    {
        ID = id;
        Stabilite = stab;
        TehlikeSeviyesi = tehlike;
    }

    public abstract void AnalizEt();

    public string DurumBilgisi()
    {
        return $"ID: {ID}, Stabilite: {Stabilite}, Tehlike: {TehlikeSeviyesi}";
    }

    protected void AzaltStabilite(double amount)
    {
        Stabilite -= amount;
        if (Stabilite <= 0)
            throw new KuantumCokusuException(ID);
    }
}

// Güvenli veri
class VeriPaketi : KuantumNesnesi
{
    public VeriPaketi(string id, double stab) : base(id, stab, 2) { }

    public override void AnalizEt()
    {
        AzaltStabilite(5);
        Console.WriteLine("Veri içeriği okundu.");
    }
}

// Tehlikeli nesne
class KaranlikMadde : KuantumNesnesi, IKritik
{
    public KaranlikMadde(string id, double stab) : base(id, stab, 8) { }

    public override void AnalizEt()
    {
        AzaltStabilite(15);
        Console.WriteLine("Karanlık madde analiz edildi.");
    }

    public void AcilDurumSogutmasi()
    {
        Stabilite = Math.Min(100, Stabilite + 50);
        Console.WriteLine("Karanlık madde soğutuldu.");
    }
}

// Çok tehlikeli
class AntiMadde : KuantumNesnesi, IKritik
{
    public AntiMadde(string id, double stab) : base(id, stab, 10) { }

    public override void AnalizEt()
    {
        AzaltStabilite(25);
        Console.WriteLine("Evrenin dokusu titriyor...");
    }

    public void AcilDurumSogutmasi()
    {
        Stabilite = Math.Min(100, Stabilite + 50);
        Console.WriteLine("AntiMadde soğutuldu.");
    }
}

// Program
class Program
{
    static List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
    static Random rnd = new Random();

    static void Main()
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\n1-Yeni Nesne Ekle 2-Listele 3-Analiz Et 4-Soğutma 5-Çıkış");
                Console.Write("Seçim: ");
                string sec = Console.ReadLine();

                if (sec == "1") YeniNesneEkle();
                else if (sec == "2") Listele();
                else if (sec == "3") AnalizEt();
                else if (sec == "4") Sogutma();
                else if (sec == "5") break;
                else Console.WriteLine("Geçersiz seçim.");
            }
        }
        catch (KuantumCokusuException)
        {
            Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
        }
    }

    static void YeniNesneEkle()
    {
        int tip = rnd.Next(3); // 0-2
        string id = Guid.NewGuid().ToString().Substring(0, 6);
        double stab = rnd.Next(60, 101);
        if (tip == 0) envanter.Add(new VeriPaketi(id, stab));
        else if (tip == 1) envanter.Add(new KaranlikMadde(id, stab));
        else envanter.Add(new AntiMadde(id, stab));

        Console.WriteLine("Yeni nesne eklendi: " + id);
    }

    static void Listele()
    {
        foreach (var n in envanter)
            Console.WriteLine(n.DurumBilgisi());
    }

    static void AnalizEt()
    {
        Console.Write("ID: ");
        string id = Console.ReadLine();
        var n = envanter.Find(x => x.ID == id);
        if (n == null) { Console.WriteLine("Bulunamadı."); return; }
        n.AnalizEt();
        Console.WriteLine(n.DurumBilgisi());
    }

    static void Sogutma()
    {
        Console.Write("ID: ");
        string id = Console.ReadLine();
        var n = envanter.Find(x => x.ID == id);
        if (n == null) { Console.WriteLine("Bulunamadı."); return; }
        if (n is IKritik k) { k.AcilDurumSogutmasi(); Console.WriteLine(n.DurumBilgisi()); }
        else Console.WriteLine("Bu nesne soğutulamaz!");
    }
}
