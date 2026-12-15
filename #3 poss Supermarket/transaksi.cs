using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3_poss_Supermarket
{
    public partial class transaksi : Form
    {
        public transaksi()
        {
            InitializeComponent();
        }
        string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=DB_POS_Supermarket;Integrated Security=True";

        private void transaksi_Load(object sender, EventArgs e)
        {
            autoloadcompletekode();
            setupkeranjang();
        }
        private void autoloadcompletekode()
        {
            AutoCompleteStringCollection sumberkode = new AutoCompleteStringCollection();
            string quary = "select distinct KodeProduct from Tbl_Products";
            using(SqlConnection conn = new SqlConnection(connect))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["KodeProduct"] != DBNull.Value)
                                {
                                    sumberkode.Add(reader["KodeProduct"].ToString());
                                }
                            }
                        }
                    }
                    txtkodeproduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    txtkodeproduct.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtkodeproduct.AutoCompleteCustomSource = sumberkode;
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Gagal memuat daftar produk dari database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private DataTable dgkeranjang = new DataTable();
        private void setupkeranjang()
        {
            dgkeranjang.Columns.Add("kodeproduct", typeof(int));
            dgkeranjang.Columns.Add("namaproduct", typeof(string));
            dgkeranjang.Columns.Add("hargaproduct", typeof(decimal));
            dgkeranjang.Columns.Add("jumlahproduct", typeof(decimal));
            dgkeranjang.Columns.Add("hargasubtotal", typeof(decimal));
            dgkeranjang.Columns.Add("hargafinal", typeof(decimal));
            dgvkeranjang.DataSource = dgkeranjang;
            dgvkeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        } 
        private void btntambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtkodeproduct.Text))
            {
                MessageBox.Show("Silakan masukkan atau scan Kode Produk!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtkodeproduct.Focus();
                return;
            }
            if (!int.TryParse(txtkodeproduct.Text, out int kodeProduct))
            {
                MessageBox.Show("Kode Produk harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal jumlahbeli = numjumlah.Value;
            string namaproduct = "";
            decimal hargaproduct = 0;
            bool produkditemukan = false;
            string quary = "select  NamaProduct,HargaProduct from Tbl_Products where KodeProduct =@kode";
            try
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    using(SqlCommand cmd = new SqlCommand(quary,conn))
                    {
                        cmd.Parameters.AddWithValue("@kode", kodeProduct);
                        using(SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                namaproduct = reader["NamaProduct"].ToString();
                                hargaproduct = Convert.ToDecimal(reader["HargaProduct"]);
                                produkditemukan = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Gagal mengambil data produk dari database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!produkditemukan)
            {

                MessageBox.Show($"Produk dengan Kode [{kodeProduct}] tidak ditemukan di database!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtkodeproduct.SelectAll();
                txtkodeproduct.Focus();
                return;
            }
            bool isExsis = false;
            foreach(DataRow row in dgkeranjang.Rows)
            {
                if (Convert.ToInt32(row["kodeproduct"]) == kodeProduct)
                {

                    decimal qytlama = Convert.ToDecimal(row["jumlahproduct"]);
                    decimal qytbaru = qytlama + jumlahbeli;

                    row["jumlahproduct"] = qytbaru;
                    row["hargasubtotal"] = qytbaru * hargaproduct;

                    decimal subtotal = Convert.ToDecimal(row["hargasubtotal"]);
                    decimal persendiscount = 0;

                    if (subtotal > 100000)
                    {
                        persendiscount = 0.10m;

                    }
                    else if (subtotal > 200000)
                    {
                        persendiscount = 0.15m;
                    }
                    else if (subtotal > 50000)
                    {
                        persendiscount = 0.05m;

                    }
                    decimal nominaldiscount = subtotal * persendiscount;
                    row["hargafinal"] = subtotal - nominaldiscount;
                    isExsis = true;
                    break;
                }


            }
            if (!isExsis)
            {
                decimal subtotal = jumlahbeli * hargaproduct;
                decimal persendiscount = 0;

                if (subtotal > 100000)
                {
                    persendiscount = 0.10m;

                }
                else if (subtotal > 200000)
                {
                    persendiscount = 0.15m;
                }
                else if (subtotal > 50000)
                {
                    persendiscount = 0.05m;

                }
                decimal nominaldiscount = subtotal * persendiscount;
                decimal hargafinal = subtotal - nominaldiscount;
                isExsis = true;


                dgkeranjang.Rows.Add(kodeProduct, namaproduct, hargaproduct, jumlahbeli, subtotal, hargafinal);

            }
            hitungrantotal();





            txtkodeproduct.Clear();
            numjumlah.Value = 1;
            txtkodeproduct.Focus();

        }

        private void hitungrantotal()
        {
            decimal subtotal = 0;
            decimal persendiscount = 0;
            foreach(DataRow row in dgkeranjang.Rows)
            {
                subtotal += Convert.ToDecimal(row["hargasubtotal"]);
            }
            if (subtotal > 100000)
            {
                persendiscount = 0.10m;

            }
            else if (subtotal > 200000)
            {
                persendiscount = 0.15m;
            }
            else if (subtotal > 50000)
            {
                persendiscount = 0.05m;

            }
            decimal nominaldiscount = subtotal * persendiscount;
            decimal hargafinal = subtotal - nominaldiscount;

            if (decimal.TryParse(txtuangbayar.Text, out decimal uangbayar))
            {
                decimal uangkembalian = uangbayar - hargafinal;

                if (uangkembalian >= 0)
                {
                    lblkembalian.Text = string.Format("Rp {0:N0", uangkembalian);
                    lblkembalian.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblkembalian.Text = string.Format("Rp {0:N0", Math.Abs(uangkembalian));
                    lblkembalian.ForeColor = System.Drawing.Color.Green;
                }
            }
            else
            {
                lblkembalian.Text = "Rp 0";
            }
            txtsubtotal.Text = string.Format("Rp {0:N0}", subtotal);
            txtdiscount.Text = string.Format("{0}% (Rp {1:N0})", persendiscount * 100, nominaldiscount);
            lbltotal.Text = string.Format("Rp {0:N0}", hargafinal);
        }
        private void btnbayar_Click(object sender, EventArgs e)
        {
            if (dgkeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang belanja masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal subtotal = 0;
            decimal persendiscount = 0;
            foreach (DataRow row in dgkeranjang.Rows)
            {
                subtotal += Convert.ToDecimal(row["hargasubtotal"]);
            }
            if (subtotal > 100000)
            {
                persendiscount = 0.10m;

            }
            else if (subtotal > 200000)
            {
                persendiscount = 0.15m;
            }
            else if (subtotal > 50000)
            {
                persendiscount = 0.05m;

            }
            decimal nominaldiscount = subtotal * persendiscount;
            decimal hargafinal = subtotal - nominaldiscount;

            if (decimal.TryParse(txtuangbayar.Text, out decimal uangbayar))
            {
                if (uangbayar < hargafinal)
                {
                    MessageBox.Show($"Uang bayar kurang! Total belanja: Rp {hargafinal:N0}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtuangbayar.Focus();
                    return;
                }
            }
            decimal uangkembalian = uangbayar - hargafinal;
            using (SqlConnection conn = new SqlConnection(connect))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                string tanggal = DateTime.Now.ToString("yyyyMMdd");
                string prefix = $"DSRX-{tanggal}-";

                string sqlUrut = "select count (*) from Tbl_Transactions where InvoiceNumber like @Prefix";
                int nomorUrut = 1;
                using (SqlCommand cmdUrut = new SqlCommand(sqlUrut, conn, trans))
                {
                    cmdUrut.Parameters.AddWithValue("@Prefix", prefix + "%");
                    nomorUrut = Convert.ToInt32(cmdUrut.ExecuteScalar()) + 1;
                }
                string noResiBaru = $"{prefix}{nomorUrut:D4}";
                int userid = 1;
                string namaKasir = "alvhin";
                try
                {
                    foreach (DataRow row in dgkeranjang.Rows)
                    {
                        int kodecheck = Convert.ToInt32(row["kodeproduct"]);
                        decimal qtybeli = Convert.ToDecimal(row["jumlahproduct"]);

                        string quarycekstok = "select StokProduct from Tbl_Products where KodeProduct =@kode";
                        using (SqlCommand cmd = new SqlCommand(quarycekstok, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@kode", kodecheck);
                            object stokDb = cmd.ExecuteScalar();

                            if (stokDb != null && stokDb != DBNull.Value)
                            {
                                decimal sisaStok = Convert.ToDecimal(stokDb);
                                if (sisaStok < qtybeli)
                                {
                                    trans.Rollback();
                                    MessageBox.Show($"Stok produk [{row["namaproduct"]}] tidak mencukupi!\nSisa stok di database: {sisaStok}",
                                                    "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                    }
                    string insert = "insert into Tbl_Transactions (InvoiceNumber,UserID,NamaKasir,KodeProduct,JumlahProduct,HargaProduct,TotalTransaction,Transactiondate)" + "values (@InvoiceNumber,@UserID,@NamaKasir,@KodeProduct,@JumlahProduct,@HargaProduct,@TotalTransaction,@Transactiondate)";
                    string update = "update Tbl_Products set StokProduct = StokProduct - @JumlahProduct where KodeProduct = @kode";
                    foreach (DataRow row in dgkeranjang.Rows)
                    {
                        int kodeProd = Convert.ToInt32(row["kodeproduct"]);
                        decimal jumlahproduk = Convert.ToDecimal(row["jumlahproduct"]);
                        using (SqlCommand cmd = new SqlCommand(insert, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceNumber", noResiBaru);
                            cmd.Parameters.AddWithValue("@UserID", userid);
                            cmd.Parameters.AddWithValue("@NamaKasir", namaKasir);
                            cmd.Parameters.AddWithValue("@KodeProduct", kodeProd);
                            cmd.Parameters.AddWithValue("@JumlahProduct", jumlahproduk);
                            cmd.Parameters.AddWithValue("@HargaProduct", Convert.ToDecimal(row["hargaproduct"]));
                            cmd.Parameters.AddWithValue("@TotalTransaction", hargafinal);
                            cmd.Parameters.AddWithValue("@Transactiondate", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                        using (SqlCommand cmdupdate = new SqlCommand(update, conn, trans))
                        {
                            cmdupdate.Parameters.AddWithValue("@JumlahProduct", jumlahproduk);
                            cmdupdate.Parameters.AddWithValue("@kode", kodeProd);
                            cmdupdate.ExecuteNonQuery();
                        }
                    }
                    trans.Commit();
                    DialogResult result = MessageBox.Show($"Transaksi Berhasil Disimpan!\n\nKembalian: Rp {uangkembalian:N0}\n\nApakah ingin cetak Struk PDF?", "Transaksi Sukses", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                   );
                    if (result == DialogResult.Yes)
                    {
                        TampilkanStrukPembayaran(noResiBaru, namaKasir, subtotal, nominaldiscount, hargafinal, uangbayar, uangkembalian);
                    }
                    ResetForm();
                }
                catch (Exception ex)
                {

                    trans.Rollback();
                    MessageBox.Show("Gagal menyimpan transaksi: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ResetForm()
        {

            if (dgkeranjang != null)
            {
                dgkeranjang.Rows.Clear();
            }


            if (txtsubtotal != null) txtsubtotal.Text = "Rp 0";
            if (txtdiscount != null) txtdiscount.Text = "0% (Rp 0)";
            if (lbltotal != null) lbltotal.Text = "Rp 0";


            if (txtuangbayar != null) txtuangbayar.Clear();
            if (lblkembalian != null)
            {
                lblkembalian.Text = "Rp 0";
                lblkembalian.ForeColor = System.Drawing.Color.Black;
            }


            if (txtkodeproduct != null) txtkodeproduct.Clear();
            numjumlah.Value = 1;


            if (txtkodeproduct != null) txtkodeproduct.Focus();

        }
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e, string noResiBaru, string namaKasir, decimal subtotal, decimal nominaldiscount, decimal hargafinal, decimal uangbayar, decimal uangkembalian)
        {
            Graphics g = e.Graphics;
            Font fontJudul = new Font("Consolas", 14, FontStyle.Bold);
            Font fontSub = new Font("Consolas", 10, FontStyle.Bold);
            Font fontNormal = new Font("Consolas", 10, FontStyle.Regular);

            float x = 60;
            float y = 60;
            string garis = new string('-', 62);
            g.DrawString(" Supermarkert 3# - STRUK PEMBAYARAN", fontJudul, Brushes.Black, x, y); y += 28;
            g.DrawString($"Tanggal Cetak  : {DateTime.Now:dd/MM/yyyy HH:mm}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString(garis, fontNormal, Brushes.Black, x, y); y += 20;

            g.DrawString($"Nomor invoice  : {noResiBaru}", fontSub, Brushes.Black, x, y); y += 20;
            g.DrawString($"Nama Kasir     : {namaKasir}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString($"subtotal       :Rp {subtotal}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString($"nominaldiscount:RP {nominaldiscount}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString($"totalbayar     :Rp {hargafinal}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString($"uang bayar     :RP {uangbayar}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString($"uang kembalian :Rp {uangkembalian}", fontNormal, Brushes.Black, x, y); y += 20;
            g.DrawString(garis, fontNormal, Brushes.Black, x, y); y += 20;

        }
        private void SimpanStrukKePdfOffline(PrintDocument doc)
        {
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            doc.PrinterSettings.PrintToFile = true;

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                FileName = "Struk supermaerkut 3#" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                doc.PrinterSettings.PrintFileName = saveDialog.FileName;
                doc.Print();
                MessageBox.Show("Struk PDF berhasil disimpan!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void TampilkanStrukPembayaran(string noResiBaru, string namaKasir, decimal subtotal, decimal nominaldiscount, decimal hargafinal, decimal uangbayar, decimal uangkembalian)
        {


            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = "Struk_";
            printDoc.PrintPage += (s, ev) => PrintDoc_PrintPage(s, ev, noResiBaru, namaKasir, subtotal, nominaldiscount, hargafinal, uangbayar, uangkembalian);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 850,
                Height = 650,
                StartPosition = FormStartPosition.CenterScreen
            };
            previewDialog.ShowDialog();

           
            DialogResult tanyaPdf = MessageBox.Show(
                "Apakah Anda ingin menyimpan struk pembayaran ini ke file PDF?",
                "Simpan Struk PDF",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (tanyaPdf == DialogResult.Yes)
            {
                SimpanStrukKePdfOffline(printDoc);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

       
    }
}
