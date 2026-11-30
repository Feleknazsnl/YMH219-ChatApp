# YMH219-ChatApp

YMH219 Nesne Tabanlı Programlama — C# Windows Forms, TCP/IP ve asenkron soket programlama (`TcpListener` / `TcpClient`) tabanlı istemci-sunucu sohbet uygulaması.

## Özellikler
- **Sunucu ve İstemci Yönetimi:** Port belirleme, sunucu başlatma ve istemci bağlantısı kurma
- **Asenkron İletişim:** Bağlantı ve mesaj akışının arayüzü kilitlemeden yönetilmesi
- **Zaman Damgalı Mesajlaşma:** Mesajların `[HH:mm:ss]` saat bilgisi ve kullanıcı adıyla listelenmesi
- **Bağlantı Sonlandırma:** Aktif oturumun güvenli şekilde kapatılması ve sistem logunun güncellenmesi

## Çalıştırma Adımları
1. Depoyu yerel makineye klonlayın veya indirin.
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın.
3. Projeyi derleyip çalıştırın ve `127.0.0.1` / `5000` portu üzerinden bağlantı testlerini gerçekleştirin.
## Test Senaryoları
1. **Sunucu Başlatma:** Belirlenen port (`5000`) üzerinden sunucunun dinlemeye alınması.
2. **İstemci Bağlantısı:** İstemcinin `127.0.0.1:5000` adresine bağlanması ve sohbete katıldığının loglanması.
3. **Mesajlaşma:** Kullanıcı adı ve `[HH:mm:ss]` zaman damgasıyla mesaj gönderimi ve alımı.
4. **Bağlantı Kesme:** Oturumun sonlandırılması, arayüz kontrollerinin güncellenmesi ve sistem loguna kaydedilmesi.
### 1. İstemci Bağlantısı
![İstemci Bağlantısı](1.png)

### 2. Mesajlaşma
![Mesajlaşma](2.png)
