const readline = require('readline');
const rl = readline.createInterface({ input: process.stdin, output: process.stdout });

// Özel Hata
class KuantumCokusuException extends Error {
    constructor(id) {
        super("Kuantum çöküşü! Patlayan nesne ID: " + id);
    }
}

// Abstract sınıf gibi ana sınıf
class KuantumNesnesi {
    constructor(id, stab, tehlike) {
        this.ID = id;
        this.stabilite = stab;
        this.tehlikeSeviyesi = tehlike;
    }
    AnalizEt() { throw "AnalizEt not implemented"; }
    DurumBilgisi() {
        return `ID: ${this.ID}, Stabilite: ${this.stabilite}, Tehlike: ${this.tehlikeSeviyesi}`;
    }
    _azaltStabilite(amount) {
        this.stabilite -= amount;
        if (this.stabilite <= 0) throw new KuantumCokusuException(this.ID);
    }
}

// Güvenli veri
class VeriPaketi extends KuantumNesnesi {
    AnalizEt() {
        this._azaltStabilite(5);
        console.log("Veri içeriği okundu.");
    }
}

// Tehlikeli nesne
class KaranlikMadde extends KuantumNesnesi {
    AnalizEt() {
        this._azaltStabilite(15);
        console.log("Karanlık madde analiz edildi.");
    }
    AcilDurumSogutmasi() {
        this.stabilite = Math.min(100, this.stabilite + 50);
        console.log("Karanlık madde soğutuldu.");
    }
}

// Çok tehlikeli nesne
class AntiMadde extends KuantumNesnesi {
    AnalizEt() {
        this._azaltStabilite(25);
        console.log("Evrenin dokusu titriyor...");
    }
    AcilDurumSogutmasi() {
        this.stabilite = Math.min(100, this.stabilite + 50);
        console.log("AntiMadde soğutuldu.");
    }
}

// Envanter
const envanter = [];

// Yeni nesne ekleme
function YeniNesneEkle() {
    const Tip = [VeriPaketi, KaranlikMadde, AntiMadde];
    const Secilen = Tip[Math.floor(Math.random() * Tip.length)];
    const id = Math.random().toString(36).substring(2, 8).toUpperCase();
    const stab = 60 + Math.floor(Math.random() * 41);
    envanter.push(new Secilen(id, stab));
    console.log("Yeni nesne eklendi:", id);
}

// Listeleme
function Listele() {
    envanter.forEach(n => console.log(n.DurumBilgisi()));
}

// ID ile nesne bulma
function Bul(id) {
    return envanter.find(n => n.ID === id);
}

// Analiz Et
async function AnalizEt() {
    const id = await new Promise(res => rl.question("ID: ", res));
    const n = Bul(id.trim());
    if (!n) { console.log("Bulunamadı"); return; }
    n.AnalizEt();
    console.log(n.DurumBilgisi());
}

// Acil Durum Soğutması
async function Sogutma() {
    const id = await new Promise(res => rl.question("ID: ", res));
    const n = Bul(id.trim());
    if (!n) { console.log("Bulunamadı"); return; }
    if (typeof n.AcilDurumSogutmasi === 'function') {
        n.AcilDurumSogutmasi();
        console.log(n.DurumBilgisi());
    } else {
        console.log("Bu nesne soğutulamaz!");
    }
}

// Ana Menü Döngüsü
async function main() {
    try {
        while (true) {
            console.log("\n1-Yeni Nesne Ekle 2-Listele 3-Analiz Et 4-Soğutma 5-Çıkış");
            const sec = await new Promise(res => rl.question("Seçim: ", res));
            if (sec === "1") YeniNesneEkle();
            else if (sec === "2") Listele();
            else if (sec === "3") await AnalizEt();
            else if (sec === "4") await Sogutma();
            else if (sec === "5") break;
            else console.log("Geçersiz seçim");
        }
    } catch (e) {
        if (e instanceof KuantumCokusuException)
            console.log("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
    } finally {
        rl.close();
    }
}

main();
