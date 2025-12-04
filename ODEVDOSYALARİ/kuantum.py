import random
import uuid

# Özel Hata
class KuantumCokusuException(Exception):
    def __init__(self, id):
        super().__init__(f"Kuantum çöküşü! Patlayan nesne ID: {id}")

# Abstract Sınıf
class KuantumNesnesi:
    def __init__(self, id, stabilite, tehlike):
        self.ID = id
        self._stabilite = stabilite
        self.tehlikeSeviyesi = tehlike

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        if value < 0:
            self._stabilite = 0
        elif value > 100:
            self._stabilite = 100
        else:
            self._stabilite = value

    def AnalizEt(self):
        raise NotImplementedError("AnalizEt abstract method")

    def DurumBilgisi(self):
        return f"ID: {self.ID}, Stabilite: {self.stabilite}, Tehlike: {self.tehlikeSeviyesi}"

    def _azalt_stabilite(self, miktar):
        self.stabilite -= miktar
        if self.stabilite <= 0:
            raise KuantumCokusuException(self.ID)

# Interface IKritik (Python'da base class ile)
class IKritik:
    def AcilDurumSogutmasi(self):
        raise NotImplementedError("AcilDurumSogutmasi abstract method")

# VeriPaketi – güvenli
class VeriPaketi(KuantumNesnesi):
    def AnalizEt(self):
        self._azalt_stabilite(5)
        print("Veri içeriği okundu.")

# Karanlık Madde – tehlikeli
class KaranlikMadde(KuantumNesnesi, IKritik):
    def AnalizEt(self):
        self._azalt_stabilite(15)
        print("Karanlık madde analiz edildi.")

    def AcilDurumSogutmasi(self):
        self.stabilite = min(100, self.stabilite + 50)
        print("Karanlık madde soğutuldu.")

# AntiMadde – çok tehlikeli
class AntiMadde(KuantumNesnesi, IKritik):
    def AnalizEt(self):
        self._azalt_stabilite(25)
        print("Evrenin dokusu titriyor...")

    def AcilDurumSogutmasi(self):
        self.stabilite = min(100, self.stabilite + 50)
        print("AntiMadde soğutuldu.")

# Envanter
envanter = []

# Yeni nesne ekleme
def YeniNesneEkle():
    tip = random.choice([VeriPaketi, KaranlikMadde, AntiMadde])
    id = str(uuid.uuid4())[:6]
    stab = random.randint(60, 100)

    # Tehlike seviyesini belirle
    if tip == VeriPaketi:
        tehlike = 2
    elif tip == KaranlikMadde:
        tehlike = 8
    else:
        tehlike = 10

    envanter.append(tip(id, stab, tehlike))
    print("Yeni nesne eklendi:", id)

# Listeleme
def Listele():
    if not envanter:
        print("Envanter boş.")
        return
    for n in envanter:
        print(n.DurumBilgisi())

# ID ile nesne bulma
def Bul(id):
    for n in envanter:
        if n.ID == id:
            return n
    return None

# Analiz et
def AnalizEt():
    id = input("Analiz edilecek nesnenin ID'si: ").strip()
    n = Bul(id)
    if not n:
        print("Nesne bulunamadı!")
        return
    n.AnalizEt()
    print(n.DurumBilgisi())

# Acil Durum Soğutması
def Sogutma():
    id = input("Soğutulacak nesnenin ID'si: ").strip()
    n = Bul(id)
    if not n:
        print("Nesne bulunamadı!")
        return
    if isinstance(n, IKritik):
        n.AcilDurumSogutmasi()
        print(n.DurumBilgisi())
    else:
        print("Bu nesne soğutulamaz!")

# Ana Menü Döngüsü
def main():
    try:
        while True:
            print("\n--- KUANTUM AMBARI KONTROL PANELİ ---")
            print("1- Yeni Nesne Ekle")
            print("2- Tüm Envanteri Listele")
            print("3- Nesneyi Analiz Et")
            print("4- Acil Durum Soğutması Yap")
            print("5- Çıkış")
            sec = input("Seçiminiz: ").strip()
            if sec == "1":
                YeniNesneEkle()
            elif sec == "2":
                Listele()
            elif sec == "3":
                AnalizEt()
            elif sec == "4":
                Sogutma()
            elif sec == "5":
                print("Program sonlandırıldı.")
                break
            else:
                print("Geçersiz seçim!")
    except KuantumCokusuException as e:
        print("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")
        print(e)

if __name__ == "__main__":
    main()
