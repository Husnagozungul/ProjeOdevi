namespace ProjeOdevi
{
    partial class VoleybolForm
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
            dtTarih = new DateTimePicker();
            cmbSaat = new ComboBox();
            btnRezervasyon = new Button();
            lstRezervasyonlar = new ListBox();
            label1 = new Label();
            txtMail = new TextBox();
            lblAd = new Label();
            lblMail = new Label();
            label2 = new Label();
            btnSil = new Button();
            SuspendLayout();
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(24, 161);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(250, 27);
            dtTarih.TabIndex = 10;
            // 
            // cmbSaat
            // 
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(24, 201);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(151, 28);
            cmbSaat.TabIndex = 11;
            cmbSaat.SelectedIndexChanged += cmbSaat_SelectedIndexChanged;
            // 
            // btnRezervasyon
            // 
            btnRezervasyon.BackColor = SystemColors.GradientActiveCaption;
            btnRezervasyon.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnRezervasyon.Location = new Point(64, 257);
            btnRezervasyon.Name = "btnRezervasyon";
            btnRezervasyon.Size = new Size(138, 46);
            btnRezervasyon.TabIndex = 12;
            btnRezervasyon.Text = "Rezervasyon yap";
            btnRezervasyon.UseVisualStyleBackColor = false;
            btnRezervasyon.Click += btnRezervasyon_Click;
            // 
            // lstRezervasyonlar
            // 
            lstRezervasyonlar.FormattingEnabled = true;
            lstRezervasyonlar.Location = new Point(616, 84);
            lstRezervasyonlar.Name = "lstRezervasyonlar";
            lstRezervasyonlar.Size = new Size(150, 104);
            lstRezervasyonlar.TabIndex = 13;
            lstRezervasyonlar.SelectedIndexChanged += lstRezervasyonlar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.FromArgb(0, 192, 192);
            label1.Location = new Point(102, 8);
            label1.Name = "label1";
            label1.Size = new Size(551, 46);
            label1.TabIndex = 14;
            label1.Text = "Voleybol Sahası için Rezervasyon ";
            // 
            // txtMail
            // 
            txtMail.Location = new Point(448, 214);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(125, 27);
            txtMail.TabIndex = 15;
            txtMail.Text = "mail gir";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(24, 56);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(71, 20);
            lblAd.TabIndex = 16;
            lblAd.Text = "Ad soyad";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(24, 84);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(38, 20);
            lblMail.TabIndex = 17;
            lblMail.Text = "Mail";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(24, 116);
            label2.Name = "label2";
            label2.Size = new Size(257, 30);
            label2.TabIndex = 18;
            label2.Text = "Lütfen gün ve saat seçiniz";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(448, 274);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 19;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // VoleybolForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(label2);
            Controls.Add(lblMail);
            Controls.Add(lblAd);
            Controls.Add(txtMail);
            Controls.Add(label1);
            Controls.Add(lstRezervasyonlar);
            Controls.Add(btnRezervasyon);
            Controls.Add(cmbSaat);
            Controls.Add(dtTarih);
            Name = "VoleybolForm";
            Text = "VoleyboForm";
            Load += VoleybolForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtTarih;
        private ComboBox cmbSaat;
        private Button btnRezervasyon;
        private ListBox lstRezervasyonlar;
        private Label label1;
        private TextBox txtMail;
        private Label lblAd;
        private Label lblMail;
        private Label label2;
        private Button btnSil;
    }
}