namespace ProjeOdevi
{
    partial class TenisForm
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
            label1 = new Label();
            label2 = new Label();
            cmbSaat = new ComboBox();
            dtTarih = new DateTimePicker();
            btnRezervasyon = new Button();
            lstRezervasyonlar = new ListBox();
            txtAd = new TextBox();
            txtMail = new TextBox();
            lblAd = new Label();
            lblMail = new Label();
            btnSil = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(141, 9);
            label1.Name = "label1";
            label1.Size = new Size(417, 46);
            label1.TabIndex = 0;
            label1.Text = "Tenis Sahası Rezervasyon";
           // label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(23, 100);
            label2.Name = "label2";
            label2.Size = new Size(248, 28);
            label2.TabIndex = 1;
            label2.Text = "Lütfen gün ve saat seçiniz";
           // label2.Click += label2_Click;
            // 
            // cmbSaat
            // 
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(23, 198);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(151, 28);
            cmbSaat.TabIndex = 9;
            cmbSaat.SelectedIndexChanged += cmbSaat_SelectedIndexChanged;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(23, 148);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(250, 27);
            dtTarih.TabIndex = 10;
            // 
            // btnRezervasyon
            // 
            btnRezervasyon.BackColor = SystemColors.ActiveCaption;
            btnRezervasyon.ForeColor = SystemColors.Desktop;
            btnRezervasyon.Location = new Point(317, 269);
            btnRezervasyon.Name = "btnRezervasyon";
            btnRezervasyon.Size = new Size(145, 43);
            btnRezervasyon.TabIndex = 11;
            btnRezervasyon.Text = "Rezervasyon yap";
            btnRezervasyon.UseVisualStyleBackColor = false;
            btnRezervasyon.Click += btnRezervasyon_Click;
            // 
            // lstRezervasyonlar
            // 
            lstRezervasyonlar.FormattingEnabled = true;
            lstRezervasyonlar.Location = new Point(638, 69);
            lstRezervasyonlar.Name = "lstRezervasyonlar";
            lstRezervasyonlar.Size = new Size(150, 104);
            lstRezervasyonlar.TabIndex = 12;
            lstRezervasyonlar.SelectedIndexChanged += lstRezervasyonlar_SelectedIndexChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(650, 285);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 13;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(650, 349);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(125, 27);
            txtMail.TabIndex = 14;
            txtMail.TextChanged += txtMail_TextChanged;
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(23, 46);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(71, 20);
            lblAd.TabIndex = 15;
            lblAd.Text = "Ad soyad";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(23, 69);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(38, 20);
            lblMail.TabIndex = 16;
            lblMail.Text = "Mail";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(551, 380);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 17;
            btnSil.Text = "button1";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // TenisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(lblMail);
            Controls.Add(lblAd);
            Controls.Add(txtMail);
            Controls.Add(txtAd);
            Controls.Add(lstRezervasyonlar);
            Controls.Add(btnRezervasyon);
            Controls.Add(dtTarih);
            Controls.Add(cmbSaat);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TenisForm";
            Text = "TenisForm";
            Load += TenisForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbSaat;
        private DateTimePicker dtTarih;
        private Button btnRezervasyon;
        private ListBox lstRezervasyonlar;
        private TextBox txtAd;
        private TextBox txtMail;
        private Label lblAd;
        private Label lblMail;
        private Button btnSil;
    }
}