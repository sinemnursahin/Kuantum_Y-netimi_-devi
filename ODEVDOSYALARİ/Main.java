import java.util.*;

class KuantumCokusuException extends RuntimeException {
    public KuantumCokusuException(String id) {
        super("Kuantum çöküşü! Patlayan nesne ID: " + id);
    }
}

// Tehlikeli nesneler için interface
interface IKritik {
    void AcilDurumSogutmasi();
}

// Abstract sınıf
abstract class KuantumNesnesi {
    public String ID;
    public double Stabilite;
    public int TehlikeSeviyesi;

    public KuantumNesnesi(String id, double stab, int tehlike) {
        ID = id;
        Stabilite = stab;
        TehlikeSeviyesi = tehlike;
    }

    public abstract void AnalizEt();

    public String DurumBilgisi() {
        return "ID: " + ID + ", Stabilite: " + Stabilite + ", Tehlike: " + TehlikeSeviyesi;
    }

    public void AzaltStabilite(double amount) {
        Stabilite -= amount;
        if (Stabilite <= 0) throw new KuantumCokusuException(ID);
    }
}

// Güvenli veri
class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id, double stab) { super(id, stab, 2); }

    public void AnalizEt() {
        AzaltStabilite(5);
        System.out.println("Veri içeriği okundu.");
    }
}

// Tehlikeli nesne
class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id, double stab) { super(id, stab, 8); }

    public void AnalizEt() {
        AzaltStabilite(15);
        System.out.println("Karanlık madde analiz edildi.");
    }

    public void AcilDurumSogutmasi() {
        Stabilite = Math.min(100, Stabilite + 50);
        System.out.println("Karanlık madde soğutuldu.");
    }
}

// Çok tehlikeli
class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id, double stab) { super(id, stab, 10); }

    public void AnalizEt() {
        AzaltStabilite(25);
        System.out.println("Evrenin dokusu titriyor...");
    }

    public void AcilDurumSogutmasi() {
        Stabilite = Math.min(100, Stabilite + 50);
        System.out.println("AntiMadde soğutuldu.");
    }
}

// Program
public class Main {
    static List<KuantumNesnesi> envanter = new ArrayList<>();
    static Random rnd = new Random();
    static Scanner sc = new Scanner(System.in);

    public static void main(String[] args) {
        try {
            while (true) {
                System.out.println("\n1-Yeni Nesne Ekle 2-Listele 3-Analiz Et 4-Soğutma 5-Çıkış");
                System.out.print("Seçim: ");
                String sec = sc.nextLine();

                if (sec.equals("1")) YeniNesneEkle();
                else if (sec.equals("2")) Listele();
                else if (sec.equals("3")) AnalizEt();
                else if (sec.equals("4")) Sogutma();
                else if (sec.equals("5")) break;
                else System.out.println("Geçersiz seçim.");
            }
        } catch (KuantumCokusuException e) {
            System.out.println("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
        }
    }

    static void YeniNesneEkle() {
        int tip = rnd.nextInt(3);
        String id = UUID.randomUUID().toString().substring(0, 6);
        double stab = 60 + rnd.nextInt(41);
        if (tip == 0) envanter.add(new VeriPaketi(id, stab));
        else if (tip == 1) envanter.add(new KaranlikMadde(id, stab));
        else envanter.add(new AntiMadde(id, stab));
        System.out.println("Yeni nesne eklendi: " + id);
    }

    static void Listele() {
        for (KuantumNesnesi n : envanter) System.out.println(n.DurumBilgisi());
    }

    static void AnalizEt() {
        System.out.print("ID: ");
        String id = sc.nextLine();
        KuantumNesnesi n = envanter.stream().filter(x -> x.ID.equals(id)).findFirst().orElse(null);
        if (n == null) { System.out.println("Bulunamadı."); return; }
        n.AnalizEt();
        System.out.println(n.DurumBilgisi());
    }

    static void Sogutma() {
        System.out.print("ID: ");
        String id = sc.nextLine();
        KuantumNesnesi n = envanter.stream().filter(x -> x.ID.equals(id)).findFirst().orElse(null);
        if (n == null) { System.out.println("Bulunamadı."); return; }
        if (n instanceof IKritik) {
            ((IKritik)n).AcilDurumSogutmasi();
            System.out.println(n.DurumBilgisi());
        } else System.out.println("Bu nesne soğutulamaz!");
    }
}
