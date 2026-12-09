namespace Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKaynak = new System.Windows.Forms.Label();
            cmbKaynak = new System.Windows.Forms.ComboBox();
            lblHedef = new System.Windows.Forms.Label();
            cmbHedef = new System.Windows.Forms.ComboBox();
            txtKaynak = new System.Windows.Forms.TextBox();
            txtSonuc = new System.Windows.Forms.TextBox();
            lblBoyut = new System.Windows.Forms.Label();
            btnCevir = new System.Windows.Forms.Button();
            btnTemizle = new System.Windows.Forms.Button();
            lblDurum = new System.Windows.Forms.Label();
            SuspendLayout();
            //
            // lblKaynak
            //
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new System.Drawing.Point(12, 16);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Text = "Kaynak dil:";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKaynak.Location = new System.Drawing.Point(90, 12);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new System.Drawing.Size(180, 23);
            cmbKaynak.TabIndex = 1;
            //
            // lblHedef
            //
            lblHedef.AutoSize = true;
            lblHedef.Location = new System.Drawing.Point(390, 16);
            lblHedef.Name = "lblHedef";
            lblHedef.Text = "Hedef dil:";
            //
            // cmbHedef
            //
            cmbHedef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbHedef.Location = new System.Drawing.Point(460, 12);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new System.Drawing.Size(180, 23);
            cmbHedef.TabIndex = 3;
            //
            // txtKaynak
            //
            txtKaynak.Multiline = true;
            txtKaynak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtKaynak.TextChanged += new System.EventHandler(txtKaynak_TextChanged);
            txtKaynak.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtKaynak.Location = new System.Drawing.Point(12, 46);
            txtKaynak.Name = "txtKaynak";
            txtKaynak.Size = new System.Drawing.Size(360, 270);
            txtKaynak.TabIndex = 4;
            //
            // txtSonuc
            //
            txtSonuc.Multiline = true;
            txtSonuc.ReadOnly = true;
            txtSonuc.BackColor = System.Drawing.Color.White;
            txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSonuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtSonuc.Location = new System.Drawing.Point(388, 46);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.Size = new System.Drawing.Size(360, 270);
            txtSonuc.TabIndex = 5;
            //
            // lblBoyut
            //
            lblBoyut.AutoSize = true;
            lblBoyut.Location = new System.Drawing.Point(12, 322);
            lblBoyut.Name = "lblBoyut";
            lblBoyut.Text = "0 / 500 bayt";
            //
            // btnCevir
            //
            btnCevir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCevir.Location = new System.Drawing.Point(12, 346);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new System.Drawing.Size(200, 36);
            btnCevir.TabIndex = 7;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += new System.EventHandler(btnCevir_Click);
            //
            // btnTemizle
            //
            btnTemizle.Location = new System.Drawing.Point(220, 346);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new System.Drawing.Size(120, 36);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += new System.EventHandler(btnTemizle_Click);
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = System.Drawing.Color.DarkBlue;
            lblDurum.Location = new System.Drawing.Point(12, 392);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 420);
            Controls.Add(lblKaynak);
            Controls.Add(cmbKaynak);
            Controls.Add(lblHedef);
            Controls.Add(cmbHedef);
            Controls.Add(txtKaynak);
            Controls.Add(txtSonuc);
            Controls.Add(lblBoyut);
            Controls.Add(btnCevir);
            Controls.Add(btnTemizle);
            Controls.Add(lblDurum);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Çeviri Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKaynak;
        private System.Windows.Forms.ComboBox cmbKaynak;
        private System.Windows.Forms.Label lblHedef;
        private System.Windows.Forms.ComboBox cmbHedef;
        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Label lblBoyut;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblDurum;
    }
}