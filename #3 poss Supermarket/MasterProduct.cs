using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3_poss_Supermarket
{
    public partial class MasterProduct : Form
    {
        public MasterProduct()
        {
            InitializeComponent();
        }
        string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=DB_POS_Supermarket;Integrated Security=True";
        private void MasterProduct_Load(object sender, EventArgs e)
        {
            Loaddgvproduct();
            Loadcmbkategori();
        }
        private int selectedproductid = 0;

            
        private void Loadcmbkategori()
        {
            using(SqlConnection conn = new SqlConnection(connect))
            {
                string quary = "Select NamaCategory,CategoryID from Tbl_Categories";
                SqlDataAdapter da = new SqlDataAdapter(quary,conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCategory.DisplayMember = "NamaCategory";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;
            }
        }
        private void Loaddgvproduct()
        {
            using(SqlConnection con = new SqlConnection(connect))
            {
                string quary = "select ProductID,KodeProduct as [kode product],NamaProduct as [Nama Product],categoryID as [KategoriID],KategoriProduct as [Kategory Product],StokProduct as [Stok Product],HargaProduct as [Harga Product] from Tbl_Products";
                SqlDataAdapter da = new SqlDataAdapter(quary,con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvproduct.DataSource = dt;
                if (dgvproduct.Columns["ProductID"] != null) dgvproduct.Columns["ProductID"].Visible = false;
            }
        }

       

        private void dgvproduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvproduct.Rows[e.RowIndex];
                selectedproductid = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtKodeproduct.Text = row.Cells["kode product"].Value.ToString();
                txtNamaProduct.Text = row.Cells["Nama Product"].Value.ToString();
                numHarga.Value = Convert.ToDecimal(row.Cells["Harga Product"].Value);
                NumStok.Value = Convert.ToDecimal(row.Cells["Stok Product"].Value);
                

            }
        } 
        private void Resetform()
        {
            txtKodeproduct.Clear();
            txtNamaProduct.Clear();
            numHarga.Value= 0;
            NumStok.Value = 0;
            selectedproductid = 0;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtKodeproduct.Text) || string.IsNullOrWhiteSpace(txtNamaProduct.Text) || cmbCategory.SelectedValue == null || numHarga.Value <= 0 || NumStok.Value <= 0)
            {
                MessageBox.Show("Lengkapi seluruh data ", "Validasi", MessageBoxButtons.OK);
            }
            string  namakategori = cmbCategory.Text.Trim().ToLower();
            using (SqlConnection conn = new SqlConnection(connect))
            {
                conn.Open();
                try
                {
                    string quary = "insert into Tbl_Products (KodeProduct,NamaProduct,categoryID,KategoriProduct,StokProduct,HargaProduct)" + " values (@kodeproduct,@NamaProduct,@KategoriID,@KategoryProduct,@StokProduct,@HargaProduct)";
                    using(SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        cmd.Parameters.AddWithValue("@kodeproduct", txtKodeproduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@NamaProduct", txtNamaProduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@KategoriID", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@KategoryProduct", namakategori);
                        cmd.Parameters.AddWithValue("@StokProduct", NumStok.Value);
                        cmd.Parameters.AddWithValue("@HargaProduct", numHarga.Value);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("data nerhasil di masukan ke dalam data base", "informasin massage", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Loaddgvproduct();
                    Resetform();
                }
                catch (Exception ex )
                {

                    MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if(selectedproductid == 0)
            {
                MessageBox.Show("pilih terlebih dahulu bagian yang mau kamu ubah", "warning message", MessageBoxButtons.OK);
            }
            try
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    string namakategori = cmbCategory.Text.Trim().ToLower();
                    string quary = "update Tbl_Products set  KodeProduct =@kodeproduct,NamaProduct =@NamaProduct,categoryID =@KategoriID,KategoriProduct =@KategoryProduct,StokProduct =@StokProduct,HargaProduct =@HargaProduct where ProductID =@id";
                    using(SqlCommand cmd = new SqlCommand(quary,conn))
                    {
                        cmd.Parameters.AddWithValue("@kodeproduct", txtKodeproduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@NamaProduct", txtNamaProduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@KategoriID", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@KategoryProduct", namakategori);
                        cmd.Parameters.AddWithValue("@StokProduct", NumStok.Value);
                        cmd.Parameters.AddWithValue("@HargaProduct", numHarga.Value);
                        cmd.Parameters.AddWithValue("@id", selectedproductid);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("data nerhasil di update ke dalam data base", "informasin massage", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Loaddgvproduct();
                    Resetform();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (selectedproductid == 0)
            {
                MessageBox.Show("pilih terlebih dahulu bagian yang mau kamu ubah", "warning message", MessageBoxButtons.OK);
            }
            using(SqlConnection conn = new SqlConnection(connect))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("delete from Tbl_Products where  ProductID =@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedproductid);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("data nerhasil di hapus di data base", "informasin massage", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Loaddgvproduct();
                Resetform();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       
    }
}
