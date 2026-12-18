using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.Forms
{
    /// <summary>
    /// Sohbet penceresi. Sadece kullanıcı etkileşiminden sorumludur;
    /// sohbet mantığı ChatServisi sınıfındadır.
    /// </summary>
    public partial class AnaForm : Form
    {
        private const string TemizleKomutu = "/temizle";

        private readonly ChatServisi _servis;

        public AnaForm()
        {
            InitializeComponent();
            _servis = new ChatServisi();
            cmbModel.Text = _servis.Model;
            txtSistemTalimati.Text = _servis.SistemTalimati;
        }

        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            SistemMesajiYaz("Hoş geldiniz! Mesajınızı yazıp Enter'a basın (alt satır için Shift+Enter). " +
                            "Geçmişi silmek için \"" + TemizleKomutu + "\" yazabilirsiniz.");
            await ModelleriYukleAsync();
            txtMesaj.Focus();
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            await MesajGonderAsync();
        }

        private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satır ekler.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private async System.Threading.Tasks.Task MesajGonderAsync()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (mesaj.Length == 0)
            {
                DurumGoster("Lütfen bir mesaj yazın.");
                return;
            }

            if (mesaj.Equals(TemizleKomutu, StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                GecmisiTemizle();
                return;
            }

            // Kullanıcının seçtiği model ve rol servise aktarılır.
            _servis.Model = string.IsNullOrWhiteSpace(cmbModel.Text) ? ChatServisi.VarsayilanModel : cmbModel.Text.Trim();
            _servis.SistemTalimati = txtSistemTalimati.Text;

            MesajYaz("Siz", mesaj, Color.FromArgb(0, 84, 166));
            txtMesaj.Clear();
            ArayuzuKilitle(true);
            DurumGoster("Bot yanıt yazıyor... (" + _servis.Model + ")");

            try
            {
                // async/await sayesinde istek sürerken arayüz donmaz.
                string yanit = await _servis.MesajGonderAsync(mesaj);
                MesajYaz("Bot", yanit, Color.FromArgb(25, 120, 60));
                DurumGoster("Hazır  |  Geçmişteki mesaj sayısı: " + _servis.Gecmis.Count);
            }
            catch (ChatServisiException ex)
            {
                HataMesajiYaz(ex.Message);
                DurumGoster("Hata: yanıt alınamadı.");
                // Kullanıcı mesajı kaybolmasın, tekrar gönderebilsin.
                txtMesaj.Text = mesaj;
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalarda da uygulama çökmez.
                HataMesajiYaz("Beklenmeyen bir hata oluştu: " + ex.Message);
                DurumGoster("Hata");
                txtMesaj.Text = mesaj;
            }
            finally
            {
                ArayuzuKilitle(false);
                txtMesaj.Focus();
            }
        }

        private async void btnModelleriYenile_Click(object? sender, EventArgs e)
        {
            await ModelleriYukleAsync();
        }

        private async System.Threading.Tasks.Task ModelleriYukleAsync()
        {
            DurumGoster("Modeller yükleniyor...");
            try
            {
                List<string> modeller = await _servis.ModelleriGetirAsync();
                string secili = cmbModel.Text;
                cmbModel.Items.Clear();
                foreach (string model in modeller)
                {
                    cmbModel.Items.Add(model);
                }

                if (modeller.Count == 0)
                {
                    DurumGoster("Sunucuda yüklü model yok. 'ollama pull " + ChatServisi.VarsayilanModel + "' komutunu çalıştırın.");
                    return;
                }

                // Önceki seçim listede yoksa ilk modeli seç.
                cmbModel.Text = modeller.Exists(m => m == secili || m == secili + ":latest") ? secili : modeller[0];
                DurumGoster("Hazır  |  " + modeller.Count + " model bulundu.");
            }
            catch (ChatServisiException ex)
            {
                HataMesajiYaz(ex.Message);
                DurumGoster("Ollama'ya bağlanılamadı.");
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            GecmisiTemizle();
        }

        private void GecmisiTemizle()
        {
            _servis.GecmisiTemizle();
            rtbSohbet.Clear();
            SistemMesajiYaz("Konuşma geçmişi temizlendi. Bot önceki mesajları artık hatırlamıyor.");
            DurumGoster("Geçmiş temizlendi.");
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_servis.Gecmis.Count == 0)
            {
                DurumGoster("Kaydedilecek mesaj yok.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Sohbet dosyası (*.chat.json)|*.chat.json|JSON (*.json)|*.json",
                FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".chat.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _servis.GecmisiKaydet(dialog.FileName);
                DurumGoster("Sohbet kaydedildi: " + dialog.FileName);
            }
            catch (ChatServisiException ex)
            {
                HataMesajiYaz(ex.Message);
            }
        }

        private void btnYukle_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Sohbet dosyası (*.chat.json)|*.chat.json|JSON (*.json)|*.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _servis.GecmisiYukle(dialog.FileName);
                rtbSohbet.Clear();
                foreach (ChatMesaji m in _servis.Gecmis)
                {
                    bool kullanici = m.Rol == ChatMesaji.RolKullanici;
                    MesajYaz(kullanici ? "Siz" : "Bot", m.Icerik,
                        kullanici ? Color.FromArgb(0, 84, 166) : Color.FromArgb(25, 120, 60));
                }
                SistemMesajiYaz("Sohbet dosyadan yüklendi; bot bu bağlamla devam edecek.");
                DurumGoster("Yüklendi  |  Geçmişteki mesaj sayısı: " + _servis.Gecmis.Count);
            }
            catch (ChatServisiException ex)
            {
                HataMesajiYaz(ex.Message);
            }
        }

        // ---------- Arayüz yardımcıları ----------

        private void MesajYaz(string gonderen, string metin, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText(gonderen + " (" + DateTime.Now.ToString("HH:mm") + "):" + Environment.NewLine);
            rtbSohbet.SelectionColor = Color.Black;
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void SistemMesajiYaz(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = Color.Gray;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Italic);
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.ScrollToCaret();
        }

        private void HataMesajiYaz(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = Color.Firebrick;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText("⚠ Hata: " + metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.ScrollToCaret();
        }

        private void ArayuzuKilitle(bool kilitli)
        {
            btnGonder.Enabled = !kilitli;
            txtMesaj.ReadOnly = kilitli;
            btnTemizle.Enabled = !kilitli;
            btnYukle.Enabled = !kilitli;
            btnKaydet.Enabled = !kilitli;
            UseWaitCursor = kilitli;
        }

        private void DurumGoster(string metin)
        {
            lblDurum.Text = metin;
        }
    }
}
