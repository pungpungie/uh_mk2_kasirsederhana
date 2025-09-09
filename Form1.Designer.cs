namespace kasirsederhana
{
    partial class Form1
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
            gbmakanminum = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            cmbminum = new ComboBox();
            cmbmakan = new ComboBox();
            gbharga = new GroupBox();
            txtminum = new TextBox();
            txtmakan = new TextBox();
            txttotal = new TextBox();
            txtbayar = new TextBox();
            txtkembali = new TextBox();
            btnproses = new Button();
            btnclear = new Button();
            btnsebelumnya = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnclose = new Button();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            nummakanan = new NumericUpDown();
            numminuman = new NumericUpDown();
            label8 = new Label();
            txtnama = new TextBox();
            gbmakanminum.SuspendLayout();
            gbharga.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nummakanan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numminuman).BeginInit();
            SuspendLayout();
            // 
            // gbmakanminum
            // 
            gbmakanminum.Controls.Add(label2);
            gbmakanminum.Controls.Add(label1);
            gbmakanminum.Controls.Add(cmbminum);
            gbmakanminum.Controls.Add(cmbmakan);
            gbmakanminum.Location = new Point(28, 24);
            gbmakanminum.Name = "gbmakanminum";
            gbmakanminum.Size = new Size(377, 165);
            gbmakanminum.TabIndex = 0;
            gbmakanminum.TabStop = false;
            gbmakanminum.Text = "Daftar Makanan dan Minuman";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 118);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 10;
            label2.Text = "Pilih Minuman";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 47);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 9;
            label1.Text = "Pilih Makanan";
            // 
            // cmbminum
            // 
            cmbminum.FormattingEnabled = true;
            cmbminum.Items.AddRange(new object[] { "Es Jeruk", "Es Teh", "Air Mineral", "Jus" });
            cmbminum.Location = new Point(146, 110);
            cmbminum.Name = "cmbminum";
            cmbminum.Size = new Size(151, 28);
            cmbminum.TabIndex = 3;
            cmbminum.SelectedIndexChanged += cmbminum_SelectedIndexChanged;
            // 
            // cmbmakan
            // 
            cmbmakan.FormattingEnabled = true;
            cmbmakan.Items.AddRange(new object[] { "Nasi Goreng", "Ayam Geprek", "Bakso" });
            cmbmakan.Location = new Point(146, 39);
            cmbmakan.Name = "cmbmakan";
            cmbmakan.Size = new Size(151, 28);
            cmbmakan.TabIndex = 2;
            cmbmakan.SelectedIndexChanged += cmbmakan_SelectedIndexChanged;
            // 
            // gbharga
            // 
            gbharga.Controls.Add(txtminum);
            gbharga.Controls.Add(txtmakan);
            gbharga.Location = new Point(428, 24);
            gbharga.Name = "gbharga";
            gbharga.Size = new Size(267, 165);
            gbharga.TabIndex = 1;
            gbharga.TabStop = false;
            gbharga.Text = "Total Harga";
            gbharga.Enter += gbharga_Enter;
            // 
            // txtminum
            // 
            txtminum.Location = new Point(32, 91);
            txtminum.Multiline = true;
            txtminum.Name = "txtminum";
            txtminum.ReadOnly = true;
            txtminum.Size = new Size(208, 34);
            txtminum.TabIndex = 3;
            txtminum.TextChanged += txtminum_TextChanged;
            // 
            // txtmakan
            // 
            txtmakan.Location = new Point(32, 46);
            txtmakan.Multiline = true;
            txtmakan.Name = "txtmakan";
            txtmakan.ReadOnly = true;
            txtmakan.Size = new Size(208, 34);
            txtmakan.TabIndex = 2;
            txtmakan.TextChanged += txtmakan_TextChanged;
            // 
            // txttotal
            // 
            txttotal.Location = new Point(428, 275);
            txttotal.Multiline = true;
            txttotal.Name = "txttotal";
            txttotal.ReadOnly = true;
            txttotal.Size = new Size(267, 34);
            txttotal.TabIndex = 3;
            txttotal.TextChanged += txttotal_TextChanged;
            // 
            // txtbayar
            // 
            txtbayar.Location = new Point(428, 315);
            txtbayar.Multiline = true;
            txtbayar.Name = "txtbayar";
            txtbayar.Size = new Size(267, 34);
            txtbayar.TabIndex = 4;
            txtbayar.TextChanged += txtbayar_TextChanged;
            // 
            // txtkembali
            // 
            txtkembali.Location = new Point(428, 357);
            txtkembali.Multiline = true;
            txtkembali.Name = "txtkembali";
            txtkembali.ReadOnly = true;
            txtkembali.Size = new Size(267, 34);
            txtkembali.TabIndex = 5;
            // 
            // btnproses
            // 
            btnproses.Location = new Point(428, 417);
            btnproses.Name = "btnproses";
            btnproses.Size = new Size(94, 40);
            btnproses.TabIndex = 6;
            btnproses.Text = "Proses";
            btnproses.UseVisualStyleBackColor = true;
            btnproses.Click += btnproses_Click;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(601, 417);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(94, 40);
            btnclear.TabIndex = 7;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // btnsebelumnya
            // 
            btnsebelumnya.Location = new Point(28, 401);
            btnsebelumnya.Name = "btnsebelumnya";
            btnsebelumnya.Size = new Size(161, 29);
            btnsebelumnya.TabIndex = 8;
            btnsebelumnya.Text = "Sebelumnya";
            btnsebelumnya.UseVisualStyleBackColor = true;
            btnsebelumnya.Click += btnsebelumnya_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(352, 275);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 10;
            label3.Text = "TOTAL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(352, 318);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 11;
            label4.Text = "BAYAR";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(352, 360);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 12;
            label5.Text = "KEMBALI";
            // 
            // btnclose
            // 
            btnclose.Location = new Point(428, 463);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(267, 40);
            btnclose.TabIndex = 13;
            btnclose.Text = "close";
            btnclose.UseVisualStyleBackColor = true;
            btnclose.Click += btnclose_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(nummakanan);
            groupBox1.Controls.Add(numminuman);
            groupBox1.Location = new Point(28, 213);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(271, 162);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 102);
            label7.Name = "label7";
            label7.Size = new Size(121, 20);
            label7.TabIndex = 21;
            label7.Text = "Jumlah Minuman";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 47);
            label6.Name = "label6";
            label6.Size = new Size(119, 20);
            label6.TabIndex = 20;
            label6.Text = "Jumlah Makanan";
            // 
            // nummakanan
            // 
            nummakanan.Location = new Point(146, 47);
            nummakanan.Name = "nummakanan";
            nummakanan.Size = new Size(103, 27);
            nummakanan.TabIndex = 18;
            nummakanan.ValueChanged += nummakanan_ValueChanged;
            // 
            // numminuman
            // 
            numminuman.Location = new Point(146, 100);
            numminuman.Name = "numminuman";
            numminuman.Size = new Size(103, 27);
            numminuman.TabIndex = 19;
            numminuman.ValueChanged += numminuman_ValueChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(336, 230);
            label8.Name = "label8";
            label8.Size = new Size(85, 20);
            label8.TabIndex = 19;
            label8.Text = "Nama Kasir";
            // 
            // txtnama
            // 
            txtnama.Location = new Point(428, 230);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(157, 27);
            txtnama.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(737, 515);
            Controls.Add(txtnama);
            Controls.Add(label8);
            Controls.Add(groupBox1);
            Controls.Add(btnclose);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnsebelumnya);
            Controls.Add(btnclear);
            Controls.Add(btnproses);
            Controls.Add(txtkembali);
            Controls.Add(txtbayar);
            Controls.Add(txttotal);
            Controls.Add(gbharga);
            Controls.Add(gbmakanminum);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            gbmakanminum.ResumeLayout(false);
            gbmakanminum.PerformLayout();
            gbharga.ResumeLayout(false);
            gbharga.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nummakanan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numminuman).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbmakanminum;
        private Label label2;
        private Label label1;
        private ComboBox cmbminum;
        private ComboBox cmbmakan;
        private GroupBox gbharga;
        private TextBox txtminum;
        private TextBox txtmakan;
        private TextBox txttotal;
        private TextBox txtbayar;
        private TextBox txtkembali;
        private Button btnproses;
        private Button btnclear;
        private Button btnsebelumnya;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnclose;
        private GroupBox groupBox1;
        private Label label7;
        private Label label6;
        private NumericUpDown nummakanan;
        private NumericUpDown numminuman;
        private Label label8;
        private TextBox txtnama;
    }
}
