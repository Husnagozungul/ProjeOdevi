namespace ProjeOdevi
{
    partial class txtSilId
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnEkle = new Button();
            btnListele = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            cmbRol = new ComboBox();
            txtMail = new TextBox();
            txtAd = new TextBox();
            lblAd = new Label();
            btnCikis = new Button();
            btnSaha = new Button();
            listRezervasyonlar = new ListBox();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.LimeGreen;
            btnEkle.ForeColor = Color.Black;
            btnEkle.Location = new Point(1038, 103);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 29);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Futbol";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click_1;
            // 
            // btnListele
            // 
            btnListele.BackColor = Color.Red;
            btnListele.Location = new Point(1038, 171);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(94, 29);
            btnListele.TabIndex = 1;
            btnListele.Text = "Basketbol";
            btnListele.UseVisualStyleBackColor = false;
            btnListele.Click += btnListele_Click_1;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Cyan;
            btnGuncelle.Location = new Point(1038, 243);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(94, 29);
            btnGuncelle.TabIndex = 2;
            btnGuncelle.Text = "Voleybol";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnVoleybol_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Yellow;
            btnSil.Location = new Point(1038, 321);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 3;
            btnSil.Text = "Tenis";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnTenis_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(33, 9);
            label1.Name = "label1";
            label1.Size = new Size(702, 54);
            label1.TabIndex = 4;
            label1.Text = "SPOR SAHASI REZARVASYON SİTESİ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbRol);
            groupBox1.Controls.Add(txtMail);
            groupBox1.Controls.Add(txtAd);
            groupBox1.Controls.Add(lblAd);
            groupBox1.Location = new Point(12, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 358);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kullanıcı Girişi";
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "-Öğrenci", "-Personel" });
            cmbRol.Location = new Point(33, 130);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(151, 28);
            cmbRol.TabIndex = 3;
            cmbRol.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(33, 84);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(125, 27);
            txtMail.TabIndex = 2;
            txtMail.TextChanged += txtMail_TextChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(135, 39);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 1;
            txtAd.TextChanged += txtAd_TextChanged;
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(33, 42);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(77, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad Soyad ";
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(684, 128);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 29);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "button2";
            btnCikis.UseVisualStyleBackColor = true;
            // 
            // btnSaha
            // 
            btnSaha.Location = new Point(684, 173);
            btnSaha.Name = "btnSaha";
            btnSaha.Size = new Size(94, 29);
            btnSaha.TabIndex = 7;
            btnSaha.Text = "button2";
            btnSaha.UseVisualStyleBackColor = true;
            // 
            // listRezervasyonlar
            // 
            listRezervasyonlar.FormattingEnabled = true;
            listRezervasyonlar.Location = new Point(684, 233);
            listRezervasyonlar.Name = "listRezervasyonlar";
            listRezervasyonlar.Size = new Size(150, 104);
            listRezervasyonlar.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(698, 421);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 9;
            // 
            // txtSilId
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1173, 529);
            Controls.Add(textBox1);
            Controls.Add(listRezervasyonlar);
            Controls.Add(btnSaha);
            Controls.Add(btnCikis);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnListele);
            Controls.Add(btnEkle);
            Name = "txtSilId";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEkle;
        private Button btnListele;
        private Button btnGuncelle;
        private Button btnSil;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cmbRol;
        private TextBox txtMail;
        private TextBox txtAd;
        private Label lblAd;
        private Button btnCikis;
        private Button btnSaha;
        private ListBox listRezervasyonlar;
        private TextBox textBox1;
    }
}
