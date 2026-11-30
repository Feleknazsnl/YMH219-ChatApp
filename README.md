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
