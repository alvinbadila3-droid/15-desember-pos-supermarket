using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3_poss_Supermarket
{
    public partial class admindasbord : Form
    {
        public admindasbord()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            transaksi from = new transaksi();
            from.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 from = new Form1();
            from.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MasterProduct fr = new MasterProduct();
            fr.Show();
            this.Hide();
        }
    }
}
