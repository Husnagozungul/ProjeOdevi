namespace ProjeOdevi
{
    partial class BasketbolForm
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
            txtMail = new TextBox();
            lblAd = new Label();
            lblMail = new Label();
            btnSil = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(210, 9);
            label1.Name = "label1";
            label1.Size = new Size(350, 50);
            label1.TabIndex = 0;
            label1.Text = "Basketbol  Shası Rezervasyon";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(29, 109);
            label2.Name = "label2";
            label2.Size = new Size(254, 28);
            label2.TabIndex = 1;
            label2.Text = "Lütfen gün ve saat  seçiniz";
            // 
            // cmbSaat
            // 
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(30, 196);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(151, 28);
            cmbSaat.TabIndex = 8;
            cmbSaat.SelectedIndexChanged += cmbSaat_SelectedIndexChanged;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(30, 149);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(250, 27);
            dtTarih.TabIndex = 9;
            // 
            // btnRezervasyon
            // 
            btnRezervasyon.BackColor = SystemColors.ActiveCaption;
            btnRezervasyon.ForeColor = SystemColors.ActiveCaptionText;
            btnRezervasyon.Location = new Point(147, 362);
            btnRezervasyon.Name = "btnRezervasyon";
            btnRezervasyon.Size = new Size(136, 43);
            btnRezervasyon.TabIndex = 10;
            btnRezervasyon.Text = "Rezervasyon yap";
            btnRezervasyon.UseVisualStyleBackColor = false;
            btnRezervasyon.Click += btnRezervasyon_Click;
            // 
            // lstRezervasyonlar
            // 
            lstRezervasyonlar.FormattingEnabled = true;
            lstRezervasyonlar.Location = new Point(562, 87);
            lstRezervasyonlar.Name = "lstRezervasyonlar";
            lstRezervasyonlar.Size = new Size(202, 164);
            lstRezervasyonlar.TabIndex = 11;
            lstRezervasyonlar.SelectedIndexChanged += lstRezervasyonlar_SelectedIndexChanged;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(340, 297);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(125, 27);
            txtMail.TabIndex = 12;
            txtMail.Text = "mail giriniz";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(12, 39);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(71, 20);
            lblAd.TabIndex = 13;
            lblAd.Text = "Ad soyad";
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(12, 70);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(38, 20);
            lblMail.TabIndex = 14;
            lblMail.Text = "Mail";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(340, 363);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(125, 42);
            btnSil.TabIndex = 15;
            btnSil.Text = "Rezervasyon sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // BasketbolForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSil);
            Controls.Add(lblMail);
            Controls.Add(lblAd);
            Controls.Add(txtMail);
            Controls.Add(lstRezervasyonlar);
            Controls.Add(btnRezervasyon);
            Controls.Add(dtTarih);
            Controls.Add(cmbSaat);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BasketbolForm";
            Text = "BasketbolForm";
            Load += BasketbolForm_Load;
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
        private TextBox txtMail;
        private Label lblAd;
        private Label lblMail;
        private Button btnSil;
    }
}