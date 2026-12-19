# Şipşak Kargo

**2D piksel sanat • Yukarıdan görünümlü teslimat ve sürüş oyunu • Unity (Windows PC ve tarayıcı / WebGL)**

Şipşak Kargo'da oyuncu bir kargo şirketinde sürücü olarak görev yapar. Dağıtım merkezinden aldığı paketleri şehir trafiğindeki diğer araçlardan kaçınarak farklı adreslere **zamanında** ve **mümkün olduğunca hasarsız** ulaştırmaya çalışır.

> Kırklareli Üniversitesi — Oyun Programlama dersi dönem projesi

---

## Özellikler

- Tek oyunculu, görev ve ilerleme tabanlı oynanış
- Yukarıdan görünümlü 2D piksel sanat şehir haritası ve akıcı araç kontrolü
- Her görev için geri sayım süresi; süre biterse görev başarısız olur ve tekrar alınabilir
- **Kazanma:** 16 teslimatın hepsini tamamlamak • **Kaybetme:** 3 görevin süresinin dolması ya da 3 paketin ağır hasar görmesi
- Çarpma şiddetine göre azalan paket dayanıklılığı; hasar görev sonu ödülünü düşürür, %0 olursa paket kullanılamaz
- Şeritleri takip eden, kavşaklarda dönen ve geçiş önceliğine uyan dinamik trafik
- Kalan süre, paket sağlığı ve çarpışma sayısına göre puan ve oyun içi para
- Üç mahalle (Çınar, Şehir Merkezi, Sahil) ve 16 teslimat adresi; görevler tamamlandıkça daha uzak ve yoğun trafikli mahalleler açılır
- Mini harita, araç çevresinde dönen yön oku ve görev sonu özet paneli
- Ana menü, duraklatma menüsü, sonuç ekranı ve en yüksek puan kaydı

## Nasıl Oynanır

1. Ana menüden **Oyuna Başla**.
2. Mavi **kargo merkezinde** aracı durdur ve **E** ile görev panosunu aç. Hedef mesafeyi, süre sınırını ve ödülü gör, görevi kabul et.
3. Paket araca yüklenir; geri sayım ve paket dayanıklılık göstergesi başlar.
4. **Mini haritayı** ve **yön okunu** takip ederek hedefe git, trafiğe ve binalara çarpmamaya çalış.
5. Sarı **teslimat noktasında** dur ve **E** ile paketi teslim et.
6. Görev sonu panelinde teslimat süresini, paket durumunu ve kazandığın ödülü gör, sonraki göreve geç.

**Kazanma ve kaybetme:** 16 teslimatın hepsini yaparsan oyunu kazanırsın. Süre biterse ya da paketin dayanıklılığı %0 olursa o görev başarısız olur ve depodan tekrar alınabilir. **3 görevin süresi dolarsa** ya da **3 paket ağır hasar görürse** oyun biter.

## Kontroller

| Tuş | İşlev |
|---|---|
| **W / ↑** | Gaz verme, hızlanma |
| **S / ↓** | Yavaşlama, fren, geri vites |
| **A / ←** | Sola dönüş |
| **D / →** | Sağa dönüş |
| **Space** | Ani fren |
| **E** | Görev alma, kargo yükleme ve teslim etme |
| **Esc** | Duraklatma menüsü / paneli kapatma |
| **Enter** | Ana menüde oyuna başlama |

## Kurulum ve Çalıştırma

**Gereksinimler**

- Unity **6000.6.12f1** (Unity 6), Universal Render Pipeline 2D
- Windows build için **Windows Build Support**, tarayıcı (itch.io) build'i için **WebGL Build Support** modülü (Unity Hub → Installs → Add modules)

**Projeyi açmak**

```bash
git clone https://github.com/betulyldrmm/SipsakKargo.git
```

1. Unity Hub → **Add project from disk** → `SipsakKargo` klasörünü seç.
2. İlk açılışta Unity `Library` klasörünü oluşturur; bu birkaç dakika sürebilir.
3. `Assets/Scenes/MainMenu.unity` sahnesini aç ve **Play**'e bas.

**Tarayıcı (WebGL / itch.io) çıktısı almak**

1. Unity üst menüsünden **Şipşak Kargo → 3 - WebGL Build Al (itch.io)**. Çıktı `Builds/WebGL` klasörüne kaydedilir.
2. Bu klasörün **içindeki** dosyaları (`index.html`, `Build`, `TemplateData`) seçip zip'le.
3. itch.io'da yeni proje oluştur, *Kind of project* olarak **HTML** seç, zip'i yükle ve **This file will be played in the browser** kutusunu işaretle. Pencere boyutu: 1280 × 720.

**Windows (.exe) çıktısı almak**

Unity üst menüsünden **Şipşak Kargo → 2 - Windows Build Al (.exe)**. Çıktı `Builds/Windows/SipsakKargo.exe` konumuna kaydedilir.

## Proje Yapısı

```
Assets/
├── Scenes/
│   ├── MainMenu.unity            # Ana menü
│   └── SipsakKargo_Game.unity    # Şehir ve oynanış sahnesi
└── SipsakKargoV34/
    ├── Scripts/                  # Oyun kodu
    │   ├── GameManager.cs            # Oyun durumu, puan, kazanma/kaybetme, rekor
    │   ├── DeliveryManager.cs        # Görev, süre, hasar, ödül, bölge ilerlemesi
    │   ├── PlayerCarController.cs    # Araç kontrolü ve fiziği
    │   ├── TrafficCar.cs             # Trafik aracı: şerit, kavşak dönüşü, geçiş önceliği
    │   ├── TrafficSpawner.cs         # Bölgeye göre trafik yoğunluğu
    │   ├── GameHUD.cs                # HUD, mini harita, görev panelleri
    │   ├── MainMenu.cs               # Ana menü ve "Nasıl Oynanır"
    │   ├── CityCamera.cs             # Kamera takibi ve yön oku
    │   ├── CityLayout.cs             # Yollar, adresler, mahalleler
    │   ├── AudioManager.cs           # Motor, efekt ve müzik
    │   └── KargoInput.cs             # Klavye girişi
    ├── Editor/
    │   ├── SipsakBuildTool.cs        # Build ayarları, Windows ve WebGL build menüsü
    │   └── SipsakKargoSetup.cs       # Şehir sahnesini oluşturan editör aracı
    ├── Art/                      # Sprite'lar
    └── Audio/                    # Ses efektleri ve müzik
```

## Ekip

| Üye | Sorumluluk Alanı |
|---|---|
| Betül Yıldırım | Sahne düzeni, piksel sanat şehir haritası, 2D görsel asset ve arayüz yerleşimi |
| Mukadder Bölükbaşı | Araç kontrolü, kargo teslimat, süre ve paket hasar sistemleri kodlaması |

## Kaynaklar ve Lisanslar

| Kaynak | Kullanım | Lisans |
|---|---|---|
| [Kenney – Roguelike Modern City](https://kenney.nl/assets/roguelike-modern-city) | Yollar, kaldırım, çim, binalar, ağaçlar, trafik araçları | CC0 |
| [Kenney – Pixel Vehicle Pack](https://kenney.nl/assets/pixel-vehicle-pack) | Ana menü ve görev panellerindeki kargo kamyoneti ve araçlar | CC0 |
| [Kenney – Game Icons](https://kenney.nl/assets/game-icons) | Yön oku, hedef, kilit, süre, ödül, hasar, ana menü ve duraklatma ikonları | CC0 |
| [Kenney – Digital Audio](https://kenney.nl/assets/digital-audio) | Kargo yükleme ve teslim onay sesleri | CC0 |
| [Freesound – lhermanns, "enginewarmup_1-loop" (#557214)](https://freesound.org/people/lhermanns/sounds/557214/) | Motor sesi | Freesound sayfasındaki lisans |
| [Freesound – kevp888, "car and motorcycle crash" (#746501)](https://freesound.org/people/kevp888/sounds/746501/) | Çarpışma efekti (kesilmiş) | Freesound sayfasındaki lisans |
| Pixabay – mfcc, "Retro Arcade Game Music" (#297305) | Arka plan müziği | Pixabay Content License |

Kenney asset'leri oyuna uyacak şekilde birleştirilmiş, yeniden renklendirilmiş veya yeniden boyutlandırılmıştır.
