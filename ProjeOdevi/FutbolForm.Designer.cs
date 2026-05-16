namespace ProjeOdevi
{
   partial class FutbolForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAd = new Label();
            lblMail = new Label();
            cmbSaat = new ComboBox();
            dtTarih = new DateTimePicker();
            btnRezervasyon = new Button();
            lstRezervasyonlar = new ListBox();
            txtMail = new TextBox();
            label1 = new Label();
            btnSil = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI Black", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.ForestGreen;
            lblBaslik.Location = new Point(145, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(455, 46);
            lblBaslik.TabIndex = 4;
            lblBaslik.Text = "Futbol Shası Rezervasyon ";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(21, 50);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(71, 20);
            lblAd.TabIndex = 5;
            lblAd.Text = "Ad soyad";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(21, 82);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(38, 20);
            lblMail.TabIndex = 6;
            lblMail.Text = "Mail";
            // 
            // cmbSaat
            // 
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(12, 211);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(151, 28);
            cmbSaat.TabIndex = 7;
            cmbSaat.SelectedIndexChanged += cmbSaat_SelectedIndexChanged;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(12, 159);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(250, 27);
            dtTarih.TabIndex = 8;
            // 
            // btnRezervasyon
            // 
            btnRezervasyon.BackColor = SystemColors.ActiveCaption;
            btnRezervasyon.Location = new Point(474, 287);
            btnRezervasyon.Name = "btnRezervasyon";
            btnRezervasyon.Size = new Size(138, 43);
            btnRezervasyon.TabIndex = 9;
            btnRezervasyon.Text = "Rezervasyon yap";
            btnRezervasyon.UseVisualStyleBackColor = false;
            btnRezervasyon.Click += btnRezervasyon_Click;
            // 
            // lstRezervasyonlar
            // 
            lstRezervasyonlar.FormattingEnabled = true;
            lstRezervasyonlar.Location = new Point(556, 82);
            lstRezervasyonlar.Name = "lstRezervasyonlar";
            lstRezervasyonlar.Size = new Size(232, 104);
            lstRezervasyonlar.TabIndex = 10;
            lstRezervasyonlar.SelectedIndexChanged += lstRezervasyonlar_SelectedIndexChanged;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(258, 239);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(125, 27);
            txtMail.TabIndex = 11;
            txtMail.Text = "mail gir";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(12, 117);
            label1.Name = "label1";
            label1.Size = new Size(248, 28);
            label1.TabIndex = 12;
            label1.Text = "Lütfen gün ve saat seçiniz";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(272, 294);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 13;
            btnSil.Text = "silme";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // FutbolForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(label1);
            Controls.Add(txtMail);
            Controls.Add(lstRezervasyonlar);
            Controls.Add(btnRezervasyon);
            Controls.Add(dtTarih);
            Controls.Add(cmbSaat);
            Controls.Add(lblMail);
            Controls.Add(lblAd);
            Controls.Add(lblBaslik);
            Name = "FutbolForm";
            Text = "FutbolForm";
            Load += FutbolForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblBaslik;
        private Label lblAd;
        private Label lblMail;
        private ComboBox cmbSaat;
        private DateTimePicker dtTarih;
        private Button btnRezervasyon;
        private ListBox lstRezervasyonlar;
        private TextBox txtMail;
        private Label label1;
        private Button btnSil;
    }
}