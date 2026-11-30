using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _serverCts;
        private readonly ConcurrentDictionary<string, IstemciBaglantisi> _istemciler = new();

        private TcpClient? _client;
        private NetworkStream? _clientStream;
        private CancellationTokenSource? _clientCts;
        private bool _sunucuModu;

        public Form1()
        {
            InitializeComponent();
            BaglaOlaylari();
            ButonDurumlariniAyarla(bagliVeyaCalisiyor: false);
        }

        private void BaglaOlaylari()
        {
            btnSunucuBaslat.Click += BtnSunucuBaslat_Click;
            btnBaglan.Click += BtnBaglan_Click;
            btnBaglantiKes.Click += BtnBaglantiKes_Click;
            btnGonder.Click += BtnGonder_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            FormClosing += Form1_FormClosing;
        }

        private async void BtnSunucuBaslat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port numarası girin (1-65535).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _serverCts = new CancellationTokenSource();
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                _sunucuModu = true;

                ButonDurumlariniAyarla(bagliVeyaCalisiyor: true);
                MesajEkle($"[Sistem] Sunucu {port} portunda dinleniyor...");

                _ = DinlemeDongusuAsync(_serverCts.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BaglantiyiTemizle();
            }
        }

        private async Task DinlemeDongusuAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested && _listener != null)
                {
                    TcpClient yeniIstemci = await _listener.AcceptTcpClientAsync(ct);
                    _ = IstemciIsleAsync(yeniIstemci, ct);
                }
            }
            catch (OperationCanceledException)
            {
                // Sunucu durduruldu
            }
            catch (Exception ex)
            {
                MesajEkle($"[Hata] Dinleme hatası: {ex.Message}");
            }
        }

        private async Task IstemciIsleAsync(TcpClient client, CancellationToken ct)
        {
            string istemciId = Guid.NewGuid().ToString("N")[..8];
            string kullaniciAdi = $"Istemci_{istemciId}";
            NetworkStream stream = client.GetStream();

            try
            {
                using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);

                string? ilkSatir = await reader.ReadLineAsync(ct);
                if (!string.IsNullOrWhiteSpace(ilkSatir) && ilkSatir.StartsWith("JOIN|"))
                {
                    kullaniciAdi = ilkSatir[5..].Trim();
                    if (string.IsNullOrWhiteSpace(kullaniciAdi))
                        kullaniciAdi = $"Istemci_{istemciId}";
                }

                var baglanti = new IstemciBaglantisi(istemciId, kullaniciAdi, client, stream);
                _istemciler[istemciId] = baglanti;
                IstemciListesiniGuncelle();

                await YayinlaAsync($"[Sistem] {kullaniciAdi} sohbete katıldı.");

                while (!ct.IsCancellationRequested)
                {
                    string? satir = await reader.ReadLineAsync(ct);
                    if (satir == null)
                        break;

                    if (satir.StartsWith("MSG|"))
                    {
                        string icerik = satir[4..];
                        await YayinlaAsync($"[{DateTime.Now:HH:mm:ss}] {kullaniciAdi}: {icerik}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Bağlantı iptal edildi
            }
            catch
            {
                // İstemci beklenmedik şekilde ayrıldı
            }
            finally
            {
                if (_istemciler.TryRemove(istemciId, out var ayrilan))
                {
                    ayrilan.Kapat();
                    IstemciListesiniGuncelle();
                    await YayinlaAsync($"[Sistem] {kullaniciAdi} sohbetten ayrıldı.");
                }
            }
        }

        private async Task YayinlaAsync(string formatliMesaj)
        {
            MesajEkle(formatliMesaj);
            byte[] veri = Encoding.UTF8.GetBytes(formatliMesaj + "\n");

            foreach (var kvp in _istemciler.ToArray())
            {
                try
                {
                    await kvp.Value.Stream.WriteAsync(veri);
                    await kvp.Value.Stream.FlushAsync();
                }
                catch
                {
                    // Yazma hatası alan istemci döngü sonunda temizlenir
                }
            }
        }

        private async void BtnBaglan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port numarası girin (1-65535).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kullaniciAdi = string.IsNullOrWhiteSpace(txtKullaniciAdi.Text)
                ? "Kullanici1"
                : txtKullaniciAdi.Text.Trim();

            try
            {
                _clientCts = new CancellationTokenSource();
                _client = new TcpClient();
                await _client.ConnectAsync("127.0.0.1", port, _clientCts.Token);
                _clientStream = _client.GetStream();
                _sunucuModu = false;

                ButonDurumlariniAyarla(bagliVeyaCalisiyor: true);
                MesajEkle($"[Sistem] 127.0.0.1:{port} adresine bağlanıldı.");

                byte[] joinVeri = Encoding.UTF8.GetBytes($"JOIN|{kullaniciAdi}\n");
                await _clientStream.WriteAsync(joinVeri, _clientCts.Token);
                await _clientStream.FlushAsync(_clientCts.Token);

                _ = IstemciOkumaDongusuAsync(_clientStream, _clientCts.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı kurulamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BaglantiyiTemizle();
            }
        }

        private async Task IstemciOkumaDongusuAsync(NetworkStream stream, CancellationToken ct)
        {
            try
            {
                using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
                while (!ct.IsCancellationRequested)
                {
                    string? satir = await reader.ReadLineAsync(ct);
                    if (satir == null)
                    {
                        MesajEkle("[Sistem] Sunucu bağlantıyı kapattı.");
                        break;
                    }

                    MesajEkle(satir);
                }
            }
            catch (OperationCanceledException)
            {
                // Bağlantı kesildi
            }
            catch (Exception ex)
            {
                MesajEkle($"[Hata] Bağlantı kesildi: {ex.Message}");
            }
            finally
            {
                if (!_sunucuModu)
                {
                    GuvenliArayuz(() => BaglantiyiTemizle());
                }
            }
        }

        private void BtnBaglantiKes_Click(object? sender, EventArgs e)
        {
            BaglantiyiTemizle();
            MesajEkle("[Sistem] Bağlantı sonlandırıldı.");
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            await MesajGonderAsync();
        }

        private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private async Task MesajGonderAsync()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj))
                return;

            string gonderen = string.IsNullOrWhiteSpace(txtKullaniciAdi.Text)
                ? "Kullanici1"
                : txtKullaniciAdi.Text.Trim();

            try
            {
                if (_sunucuModu)
                {
                    await YayinlaAsync($"[{DateTime.Now:HH:mm:ss}] {gonderen} (Sunucu): {mesaj}");
                }
                else if (_clientStream != null && _client?.Connected == true)
                {
                    byte[] veri = Encoding.UTF8.GetBytes($"MSG|{mesaj}\n");
                    await _clientStream.WriteAsync(veri);
                    await _clientStream.FlushAsync();
                }
                else
                {
                    MessageBox.Show("Önce sunucuyu başlatın veya bir sunucuya bağlanın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mesaj gönderilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BaglantiyiTemizle()
        {
            _serverCts?.Cancel();
            _serverCts?.Dispose();
            _serverCts = null;

            _clientCts?.Cancel();
            _clientCts?.Dispose();
            _clientCts = null;

            try { _listener?.Stop(); } catch { }
            _listener = null;

            foreach (var kvp in _istemciler.ToArray())
            {
                if (_istemciler.TryRemove(kvp.Key, out var baglanti))
                {
                    baglanti.Kapat();
                }
            }

            try { _clientStream?.Close(); } catch { }
            _clientStream = null;

            try { _client?.Close(); } catch { }
            _client = null;

            _sunucuModu = false;
            IstemciListesiniGuncelle();
            ButonDurumlariniAyarla(bagliVeyaCalisiyor: false);
        }

        private void ButonDurumlariniAyarla(bool bagliVeyaCalisiyor)
        {
            btnSunucuBaslat.Enabled = !bagliVeyaCalisiyor;
            btnBaglan.Enabled = !bagliVeyaCalisiyor;
            txtPort.Enabled = !bagliVeyaCalisiyor;
            btnBaglantiKes.Enabled = bagliVeyaCalisiyor;
            btnGonder.Enabled = bagliVeyaCalisiyor;
        }

        private void MesajEkle(string mesaj)
        {
            GuvenliArayuz(() =>
            {
                lstMesajlar.Items.Add(mesaj);
                lstMesajlar.TopIndex = Math.Max(0, lstMesajlar.Items.Count - 1);
            });
        }

        private void IstemciListesiniGuncelle()
        {
            GuvenliArayuz(() =>
            {
                lstIstemciler.Items.Clear();
                foreach (var item in _istemciler.Values)
                {
                    lstIstemciler.Items.Add(item.KullaniciAdi);
                }
            });
        }

        private void GuvenliArayuz(Action action)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            BaglantiyiTemizle();
        }

        private sealed class IstemciBaglantisi
        {
            public string Id { get; }
            public string KullaniciAdi { get; }
            public TcpClient Client { get; }
            public NetworkStream Stream { get; }

            public IstemciBaglantisi(string id, string kullaniciAdi, TcpClient client, NetworkStream stream)
            {
                Id = id;
                KullaniciAdi = kullaniciAdi;
                Client = client;
                Stream = stream;
            }

            public void Kapat()
            {
                try { Stream.Close(); } catch { }
                try { Client.Close(); } catch { }
            }
        }
    }
}