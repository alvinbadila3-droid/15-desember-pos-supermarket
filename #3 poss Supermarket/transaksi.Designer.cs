namespace _3_poss_Supermarket
{
    partial class transaksi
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
            this.txtkodeproduct = new System.Windows.Forms.TextBox();
            this.numjumlah = new System.Windows.Forms.NumericUpDown();
            this.dgvkeranjang = new System.Windows.Forms.DataGridView();
            this.txtuangbayar = new System.Windows.Forms.TextBox();
            this.lblkembalian = new System.Windows.Forms.Label();
            this.txtsubtotal = new System.Windows.Forms.TextBox();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btntambah = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnbayar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numjumlah)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvkeranjang)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtkodeproduct
            // 
            this.txtkodeproduct.Location = new System.Drawing.Point(103, 122);
            this.txtkodeproduct.Name = "txtkodeproduct";
            this.txtkodeproduct.Size = new System.Drawing.Size(120, 22);
            this.txtkodeproduct.TabIndex = 0;
            // 
            // numjumlah
            // 
            this.numjumlah.Location = new System.Drawing.Point(103, 167);
            this.numjumlah.Name = "numjumlah";
            this.numjumlah.Size = new System.Drawing.Size(120, 22);
            this.numjumlah.TabIndex = 1;
            // 
            // dgvkeranjang
            // 
            this.dgvkeranjang.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dgvkeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvkeranjang.Location = new System.Drawing.Point(284, 36);
            this.dgvkeranjang.Name = "dgvkeranjang";
            this.dgvkeranjang.RowHeadersWidth = 51;
            this.dgvkeranjang.RowTemplate.Height = 24;
            this.dgvkeranjang.Size = new System.Drawing.Size(493, 172);
            this.dgvkeranjang.TabIndex = 2;
            // 
            // txtuangbayar
            // 
            this.txtuangbayar.Location = new System.Drawing.Point(377, 339);
            this.txtuangbayar.Name = "txtuangbayar";
            this.txtuangbayar.Size = new System.Drawing.Size(120, 22);
            this.txtuangbayar.TabIndex = 3;
            // 
            // lblkembalian
            // 
            this.lblkembalian.AutoSize = true;
            this.lblkembalian.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblkembalian.Location = new System.Drawing.Point(384, 374);
            this.lblkembalian.Name = "lblkembalian";
            this.lblkembalian.Size = new System.Drawing.Size(27, 20);
            this.lblkembalian.TabIndex = 13;
            this.lblkembalian.Text = "Rp";
            // 
            // txtsubtotal
            // 
            this.txtsubtotal.Location = new System.Drawing.Point(315, 283);
            this.txtsubtotal.Name = "txtsubtotal";
            this.txtsubtotal.Size = new System.Drawing.Size(100, 22);
            this.txtsubtotal.TabIndex = 14;
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(458, 283);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(100, 22);
            this.txtdiscount.TabIndex = 15;
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(555, 341);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(27, 20);
            this.lbltotal.TabIndex = 16;
            this.lbltotal.Text = "Rp";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(27, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(196, 31);
            this.label6.TabIndex = 18;
            this.label6.Text = "Pos SuperMarket";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 20);
            this.label2.TabIndex = 19;
            this.label2.Text = "Kode Product";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 20);
            this.label4.TabIndex = 20;
            this.label4.Text = "Jumlah";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // btntambah
            // 
            this.btntambah.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntambah.Location = new System.Drawing.Point(130, 230);
            this.btntambah.Name = "btntambah";
            this.btntambah.Size = new System.Drawing.Size(93, 35);
            this.btntambah.TabIndex = 21;
            this.btntambah.Text = "Tambahkan";
            this.btntambah.UseVisualStyleBackColor = true;
            this.btntambah.Click += new System.EventHandler(this.btntambah_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.btntambah);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.numjumlah);
            this.panel1.Controls.Add(this.txtkodeproduct);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(248, 438);
            this.panel1.TabIndex = 22;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(364, 316);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 20);
            this.label5.TabIndex = 23;
            this.label5.Text = "UangBayar";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(301, 260);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 20);
            this.label7.TabIndex = 24;
            this.label7.Text = "SubTotal";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(445, 260);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 20);
            this.label8.TabIndex = 25;
            this.label8.Text = "Discount";
            // 
            // btnbayar
            // 
            this.btnbayar.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbayar.Location = new System.Drawing.Point(656, 377);
            this.btnbayar.Name = "btnbayar";
            this.btnbayar.Size = new System.Drawing.Size(121, 53);
            this.btnbayar.TabIndex = 22;
            this.btnbayar.Text = "Bayar";
            this.btnbayar.UseVisualStyleBackColor = true;
            this.btnbayar.Click += new System.EventHandler(this.btnbayar_Click);
            // 
            // transaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnbayar);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.txtdiscount);
            this.Controls.Add(this.txtsubtotal);
            this.Controls.Add(this.lblkembalian);
            this.Controls.Add(this.txtuangbayar);
            this.Controls.Add(this.dgvkeranjang);
            this.Name = "transaksi";
            this.Text = "transaksi";
            this.Load += new System.EventHandler(this.transaksi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numjumlah)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvkeranjang)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtkodeproduct;
        private System.Windows.Forms.NumericUpDown numjumlah;
        private System.Windows.Forms.DataGridView dgvkeranjang;
        private System.Windows.Forms.TextBox txtuangbayar;
        private System.Windows.Forms.Label lblkembalian;
        private System.Windows.Forms.TextBox txtsubtotal;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btntambah;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnbayar;
    }
}