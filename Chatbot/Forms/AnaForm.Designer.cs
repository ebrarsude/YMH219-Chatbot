namespace Chatbot.Forms
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _servis.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlUst = new System.Windows.Forms.Panel();
            lblModel = new System.Windows.Forms.Label();
            cmbModel = new System.Windows.Forms.ComboBox();
            btnModelleriYenile = new System.Windows.Forms.Button();
            lblRol = new System.Windows.Forms.Label();
            txtSistemTalimati = new System.Windows.Forms.TextBox();
            btnTemizle = new System.Windows.Forms.Button();
            btnKaydet = new System.Windows.Forms.Button();
            btnYukle = new System.Windows.Forms.Button();
            rtbSohbet = new System.Windows.Forms.RichTextBox();
            pnlAlt = new System.Windows.Forms.Panel();
            txtMesaj = new System.Windows.Forms.TextBox();
            btnGonder = new System.Windows.Forms.Button();
            stsDurum = new System.Windows.Forms.StatusStrip();
            lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            stsDurum.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblModel);
            pnlUst.Controls.Add(cmbModel);
            pnlUst.Controls.Add(btnModelleriYenile);
            pnlUst.Controls.Add(lblRol);
            pnlUst.Controls.Add(txtSistemTalimati);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(btnKaydet);
            pnlUst.Controls.Add(btnYukle);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Size = new System.Drawing.Size(784, 76);
            pnlUst.Padding = new System.Windows.Forms.Padding(8);
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new System.Drawing.Point(10, 14);
            lblModel.Text = "Model:";
            //
            // cmbModel
            //
            cmbModel.Location = new System.Drawing.Point(80, 10);
            cmbModel.Size = new System.Drawing.Size(180, 24);
            cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            //
            // btnModelleriYenile
            //
            btnModelleriYenile.Location = new System.Drawing.Point(266, 9);
            btnModelleriYenile.Size = new System.Drawing.Size(80, 27);
            btnModelleriYenile.Text = "Yenile";
            btnModelleriYenile.Click += btnModelleriYenile_Click;
            //
            // btnTemizle
            //
            btnTemizle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTemizle.Location = new System.Drawing.Point(500, 9);
            btnTemizle.Size = new System.Drawing.Size(120, 27);
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKaydet.Location = new System.Drawing.Point(626, 9);
            btnKaydet.Size = new System.Drawing.Size(70, 27);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnYukle
            //
            btnYukle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnYukle.Location = new System.Drawing.Point(702, 9);
            btnYukle.Size = new System.Drawing.Size(70, 27);
            btnYukle.Text = "Yükle";
            btnYukle.Click += btnYukle_Click;
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.Location = new System.Drawing.Point(10, 47);
            lblRol.Text = "Bot rolü:";
            //
            // txtSistemTalimati
            //
            txtSistemTalimati.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left
                                       | System.Windows.Forms.AnchorStyles.Right;
            txtSistemTalimati.Location = new System.Drawing.Point(80, 43);
            txtSistemTalimati.Size = new System.Drawing.Size(692, 24);
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = System.Drawing.Color.White;
            rtbSohbet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbSohbet.Font = new System.Drawing.Font("Segoe UI", 10F);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.TabStop = false;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Size = new System.Drawing.Size(784, 72);
            pnlAlt.Padding = new System.Windows.Forms.Padding(8);
            //
            // txtMesaj
            //
            txtMesaj.Dock = System.Windows.Forms.DockStyle.Fill;
            txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtMesaj.Multiline = true;
            txtMesaj.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Dock = System.Windows.Forms.DockStyle.Right;
            btnGonder.Width = 100;
            btnGonder.Text = "Gönder";
            btnGonder.Click += btnGonder_Click;
            //
            // stsDurum
            //
            stsDurum.Items.Add(lblDurum);
            lblDurum.Text = "Hazır";
            //
            // AnaForm
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(784, 561);
            MinimumSize = new System.Drawing.Size(640, 420);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Controls.Add(stsDurum);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot - LLM ile Sohbet";
            Load += AnaForm_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            stsDurum.ResumeLayout(false);
            stsDurum.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Button btnModelleriYenile;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.TextBox txtSistemTalimati;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.StatusStrip stsDurum;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
