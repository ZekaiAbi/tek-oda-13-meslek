# Tek Oda, 13 Meslek

**Abin anlatsın, sen yap.**

Gri kutulardan başlayıp meslek meslek bitmiş bir oyun odasına dönüşen küçük Unity projesi. Anahtarı al, kapıyı aç, geç. Odanın 11 hâli de aynı sahnede duruyor. Odayı Claude Code kurdu.

![Odanın gri ve bitmiş hâli](Belge/oda.png)

[ZekAI Abi](https://www.youtube.com/@ZekaiAbi) YouTube kanalındaki ["Oyun Sektöründe Hangi İş Sana Göre?"](https://youtu.be/kkOc-Ii0aPs) videosunun projesi.

## Nasıl açarım?

1. Bu sayfada yeşil **Code** düğmesine bas, **Download ZIP** de ve zip'i bir klasöre çıkar.
2. Unity Hub'dan **Unity 6.7 LTS (6000.7.0f1)** sürümünü kur.
3. Hub'da **Add → Add project from disk** de, çıkardığın klasörü seç. İlk açılış birkaç dakika sürebilir; Unity dosyaları içeri alıyor.
4. Project penceresinde `Assets/TekKapi/TekKapi.unity` sahnesini aç, **Play**'e bas.

## Tuşlar

| Tuş | Ne yapar? |
|---|---|
| Ok tuşları | Yürütür |
| Boşluk | Zıplatır |
| E | Anahtar sendeyken kapıyı açar |

## Odanın 11 hâli

Sahnede `RoomStages` bileşenini taşıyan nesneyi seç, **Stage** sayısını değiştir, **Play**'e bas.

| Stage | Odaya ne geliyor? | Kim yapıyor? |
|---|---|---|
| 1 | Gri zemin, duvar, kapı, anahtar | Başlangıç |
| 2 | Kural: anahtarı alan E ile kapıyı açar, kapı bir süre sonra kapanır | Oyun tasarımcısı |
| 3 | Anahtar yüksek kutuya çıkar, basamak ve yol gösteren ışık gelir | Bölüm tasarımcısı |
| 4 | Kenardan yeni ayrılmışken basılan zıplama da sayılır | Programcı |
| 5 | Oyunda değişen bir şey yok; bu adım videodaki çizim | Konsept sanatçısı |
| 6 | Taş oda, ahşap kapı, karakter, ışık | 3D sanatçı |
| 7 | Kapı önce sarsılır, sonra ağır ağır açılır | Animatör |
| 8 | Toz, anahtar parıltısı, kapıdan sızan ışık | Efekt ve teknik sanatçı |
| 9 | Kapının üstünde tek simge | Arayüz tasarımcısı |
| 10 | Kapının yanında tek satırlık tabela | Oyun yazarı |
| 11 | Adım, anahtar, kapı ve oda sesi | Ses tasarımcısı |

Test uzmanı, yapımcı ve pazarlama odaya yeni bir hâl eklemiyor; onların ne yaptığı videoda.

Kapının açık kalma süresi `Door` bileşenindeki **Open Seconds** sayısı. Videodaki gibi 1 ve 4 yapıp dene.

## Videodaki iki prompt

Videonun yapay zekâ bölümünde, boş bir projede ikinci bir gri oda kurmak için bunları yazdım. Bu depodaki oda o değil; o, önceden yazılmış bir plana göre tek uzun oturumda hazırlandı.

**1 · Odayı kur**

```
Boş sahnede küçük bir oda kur: gri zemin, gri duvarlar, karşı duvarda kırmızı bir kapı. Solda yüksek bir gri kutu, üstünde sarı bir anahtar. Yanında basamak olacak alçak bir kutu. Hepsini Unity'nin kendi şekilleriyle yap. Kamera odanın tamamını görsün.
```

**2 · Oyuncuyu ekle**

```
Mavi kapsülden bir oyuncu ekle. Ok tuşlarıyla yürüsün, Boşluk ile zıplasın. Alçak kutudan yüksek kutuya zıplayabilsin. Anahtara dokununca anahtarı alsın.
```

Claude Code 2.1.358 ve Opus 5.6 ile ikisi de ilk denemede çalıştı (48 sn ve 1 dk 10 sn). Tek deneme bu; sende farklı çıkabilir.

## Lisanslar

Kod, sahne ve modeller serbestçe kullanılabilir. Hazır parçalar kendi lisanslarıyla geliyor:

| Parça | Kaynak | Lisans |
|---|---|---|
| Adım, anahtar, zıplama, iniş ve kapı sesleri (`.ogg`) | [kenney.nl](https://kenney.nl) | CC0 |
| Baloo 2 yazı tipi | `Assets/TekKapi/Fonts/OFL.txt` | SIL Open Font License |
