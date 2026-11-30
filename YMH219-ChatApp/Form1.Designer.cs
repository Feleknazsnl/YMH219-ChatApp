namespace YMH219_ChatApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtPort;
        private TextBox txtKullaniciAdi;
        private TextBox txtMesaj;
        private Button btnSunucuBaslat;
        private Button btnBaglan;
        private Button btnBaglantiKes;
        private Button btnGonder;
        private ListBox lstMesajlar;
        private ListBox lstIstemciler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPort = new TextBox();
            this.txtKullaniciAdi = new TextBox();
            this.txtMesaj = new TextBox();
            this.btnSunucuBaslat = new Button();
            this.btnBaglan = new Button();
            this.btnBaglantiKes = new Button();
            this.btnGonder = new Button();
            this.lstMesajlar = new ListBox();
            this.lstIstemciler = new ListBox();
            this.SuspendLayout();

            // txtPort
            this.txtPort.Location = new Point(20, 20);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new Size(90, 27);
            this.txtPort.Text = "5000";

            // txtKullaniciAdi
            this.txtKullaniciAdi.Location = new Point(120, 20);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new Size(140, 27);
            this.txtKullaniciAdi.Text = "Kullanici1";

            // btnSunucuBaslat
            this.btnSunucuBaslat.Location = new Point(275, 19);
            this.btnSunucuBaslat.Name = "btnSunucuBaslat";
            this.btnSunucuBaslat.Size = new Size(135, 29);
            this.btnSunucuBaslat.Text = "Sunucuyu Başlat";

            // btnBaglan
            this.btnBaglan.Location = new Point(420, 19);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new Size(90, 29);
            this.btnBaglan.Text = "Bağlan";

            // btnBaglantiKes
            this.btnBaglantiKes.Location = new Point(520, 19);
            this.btnBaglantiKes.Name = "btnBaglantiKes";
            this.btnBaglantiKes.Size = new Size(125, 29);
            this.btnBaglantiKes.Text = "Bağlantıyı Kes";

            // lstMesajlar
            this.lstMesajlar.FormattingEnabled = true;
            this.lstMesajlar.ItemHeight = 20;
            this.lstMesajlar.Location = new Point(20, 62);
            this.lstMesajlar.Name = "lstMesajlar";
            this.lstMesajlar.Size = new Size(445, 284);

            // lstIstemciler
            this.lstIstemciler.FormattingEnabled = true;
            this.lstIstemciler.ItemHeight = 20;
            this.lstIstemciler.Location = new Point(480, 62);
            this.lstIstemciler.Name = "lstIstemciler";
            this.lstIstemciler.Size = new Size(165, 284);

            // txtMesaj
            this.txtMesaj.Location = new Point(20, 360);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new Size(525, 27);

            // btnGonder
            this.btnGonder.Location = new Point(555, 359);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new Size(90, 29);
            this.btnGonder.Text = "Gönder";

            // Form1
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(665, 410);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.txtMesaj);
            this.Controls.Add(this.lstIstemciler);
            this.Controls.Add(this.lstMesajlar);
            this.Controls.Add(this.btnBaglantiKes);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.btnSunucuBaslat);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.txtPort);
            this.Name = "Form1";
            this.Text = "YMH219 - TCP Chat";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}