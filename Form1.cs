namespace kasirsederhana
{

    public partial class Form1 : Form
    {
        // Tambahan variabel harga satuan
        int hargaMakanSatuan = 0;
        int hargaMinumSatuan = 0;

        public Form1()
        {
            InitializeComponent();
        }

        public void Total()
        {
            int total, hrgmakan = 0, hrgminum = 0;
            int.TryParse(txtmakan.Text, out hrgmakan);
            int.TryParse(txtminum.Text, out hrgminum);
            total = hrgmakan + hrgminum;

            txttotal.Text = Convert.ToString(total);

        }

        private void btnsebelumnya_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); //memanggil form
            form2.Show(); //menampilkan form yg dituju
            this.Hide(); //menyembunyikan form sebelumnya
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            cmbmakan.SelectedIndex = -1;
            cmbminum.SelectedIndex = -1;
            nummakanan.Value = 0;
            numminuman.Value = 0;
            txtnama.Text = "";
            txtmakan.Text = "0";
            txtminum.Text = "0";
            txttotal.Text = "0";
            txtbayar.Text = "0";
            txtkembali.Text = "0";
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txttotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void gbharga_Enter(object sender, EventArgs e)
        {

        }

        private void cmbmakan_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;

            pilih = cmbmakan.SelectedIndex;
            switch (pilih)
            {
                case 0: hargaMakanSatuan = 12000; break;
                case 1: hargaMakanSatuan = 10000; break;
                case 2: hargaMakanSatuan = 15000; break;
                default: hargaMakanSatuan = 0; break;
            }
            txtmakan.Text = (hargaMakanSatuan * (int)nummakanan.Value).ToString();
            Total();
        }

        private void txtbayar_TextChanged(object sender, EventArgs e)
        {
            if (txtbayar.Text == "" || txtbayar.Text == "")
            {
                txtbayar.Text = "0";
            }
            else
            {
                int a = Convert.ToInt32(txtbayar.Text);
                int b = Convert.ToInt32(txttotal.Text);
                int kembali = 0;
                kembali = a - b;
                txtkembali.Text = kembali.ToString();
            }
        }

        private void txtminum_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbminum_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;
            pilih = cmbminum.SelectedIndex;
            switch (pilih)
            {
                case 0: hargaMinumSatuan = 5000; break;
                case 1: hargaMinumSatuan = 4000; break;
                case 2: hargaMinumSatuan = 4000; break;
                case 3: hargaMinumSatuan = 2500; break;
                default: hargaMinumSatuan = 0; break;
            }
            txtminum.Text = (hargaMinumSatuan * (int)numminuman.Value).ToString();
            Total();
        }

        private void btnproses_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnama.Text))
            {
                MessageBox.Show("Silakan isi nama kasir terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnama.Focus(); // arahkan kursor kembali ke textbox
                return; // hentikan proses supaya struk tidak keluar
            }

            // Kalau sudah diisi → ambil nama kasir
            string namaKasir = txtnama.Text;

            // Ambil data makanan
            string makanan = cmbmakan.SelectedItem != null ? cmbmakan.SelectedItem.ToString() : "-";
            int jmlMakan = (int)nummakanan.Value;
            int totalMakan = 0;
            int.TryParse(txtmakan.Text, out totalMakan);

            // Ambil data minuman
            string minuman = cmbminum.SelectedItem != null ? cmbminum.SelectedItem.ToString() : "-";
            int jmlMinum = (int)numminuman.Value;
            int totalMinum = 0;
            int.TryParse(txtminum.Text, out totalMinum);

            // Ambil total pembayaran
            int total = 0;
            int bayar = 0;
            int kembali = 0;
            int.TryParse(txttotal.Text, out total);
            int.TryParse(txtbayar.Text, out bayar);
            int.TryParse(txtkembali.Text, out kembali);

            // Buat isi struk
            string struk = "===== STRUK PENJUALAN =====\n\n" +
                           $"Kasir    : {namaKasir}\n" +
                           $"Tanggal  : {DateTime.Now:dd/MM/yyyy HH:mm}\n\n" +
                           $"Makanan  : {makanan} x{jmlMakan} = Rp {totalMakan}\n" +
                           $"Minuman  : {minuman} x{jmlMinum} = Rp {totalMinum}\n" +
                           "-----------------------------\n" +
                           $"Total     : Rp {total}\n" +
                           $"Bayar     : Rp {bayar}\n" +
                           $"Kembali   : Rp {kembali}\n" +
                           "=============================\n" +
                           "Terima kasih telah berbelanja!";

            // Tampilkan di MessageBox
            MessageBox.Show(struk, "Struk Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void nummakanan_ValueChanged(object sender, EventArgs e)
        {
            txtmakan.Text = (hargaMakanSatuan * (int)nummakanan.Value).ToString();
            Total();
        }

        private void numminuman_ValueChanged(object sender, EventArgs e)
        {
            txtminum.Text = (hargaMinumSatuan * (int)numminuman.Value).ToString();
            Total();
        }

        private void txtmakan_TextChanged(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtnama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
