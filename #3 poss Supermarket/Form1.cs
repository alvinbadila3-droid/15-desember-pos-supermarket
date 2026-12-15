using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3_poss_Supermarket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=DB_POS_Supermarket;Integrated Security=True";


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }  
        
        
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPaswword.Text))
            {
                MessageBox.Show("Password atau username belum di isi tolong di isis terlebih dahulu", "warning Message", MessageBoxButtons.OK);

            }
            else
            {
                try
                {
                    using(SqlConnection conn = new SqlConnection(connect))
                    {
                        conn.Open();
                        string password = SWcurityHelper.Haspassword(txtPaswword.Text.Trim());
                        string quary = "select count (*) from Tbl_Users where Username =@usern and Password =@pass";
                        using(SqlCommand cmd = new SqlCommand(quary,conn))
                        {
                            cmd.Parameters.AddWithValue("@usern",txtUsername.Text.Trim());
                            cmd.Parameters.AddWithValue("@Pass", password);
                            int rowcount = (int)cmd.ExecuteScalar();
                            if(rowcount  > 0)
                            {
                                string role = " select Role from Tbl_Users where Username =@usern and Password =@pass";
                                using(SqlCommand cmdrole = new SqlCommand(role, conn))
                                {
                                    cmdrole.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                                    cmdrole.Parameters.AddWithValue("@pass", password);
                                    string userrole = cmdrole.ExecuteScalar() as string;
                                    if (userrole == "Admin")
                                    {
                                        admindasbord fr = new admindasbord();
                                        fr.Show();
                                        this.Hide();

                                    }
                                    else if (userrole == "Kasir")
                                    {
                                        kasirdasbord fr = new kasirdasbord();
                                        fr.Show();
                                        this.Hide();
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Passoword atau username salah/tidak terdaftar dalam data base ","eror Message",MessageBoxButtons.OK,MessageBoxIcon.Error);
                                conn.Close();
                            }
                        }
                    }
                }
                catch (Exception ex )
                {

                    MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


             }
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
