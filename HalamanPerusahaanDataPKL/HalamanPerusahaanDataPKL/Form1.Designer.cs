namespace HalamanPerusahaanDataPKL
{
    partial class Form1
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
            this.txtnohp = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtperusahaan = new System.Windows.Forms.TextBox();
            this.txtalamat = new System.Windows.Forms.TextBox();
            this.txtusaha = new System.Windows.Forms.TextBox();
            this.txtpembimbing = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnhapus = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            this.btntambah = new System.Windows.Forms.Button();
            this.btnkembali = new System.Windows.Forms.Button();
            this.TabelData = new System.Windows.Forms.DataGridView();
            this.NamaPerusahaan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Alamat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BIdangUsaha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PembimbingIndustri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoHP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.TabelData)).BeginInit();
            this.SuspendLayout();
            // 
            // txtnohp
            // 
            this.txtnohp.Location = new System.Drawing.Point(396, 495);
            this.txtnohp.Name = "txtnohp";
            this.txtnohp.Size = new System.Drawing.Size(607, 31);
            this.txtnohp.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(123, 495);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 29);
            this.label6.TabIndex = 21;
            this.label6.Text = "No. HP";
            // 
            // txtperusahaan
            // 
            this.txtperusahaan.Location = new System.Drawing.Point(396, 167);
            this.txtperusahaan.Name = "txtperusahaan";
            this.txtperusahaan.Size = new System.Drawing.Size(607, 31);
            this.txtperusahaan.TabIndex = 20;
            // 
            // txtalamat
            // 
            this.txtalamat.Location = new System.Drawing.Point(396, 242);
            this.txtalamat.Name = "txtalamat";
            this.txtalamat.Size = new System.Drawing.Size(607, 31);
            this.txtalamat.TabIndex = 19;
            // 
            // txtusaha
            // 
            this.txtusaha.Location = new System.Drawing.Point(396, 322);
            this.txtusaha.Name = "txtusaha";
            this.txtusaha.Size = new System.Drawing.Size(607, 31);
            this.txtusaha.TabIndex = 18;
            this.txtusaha.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtpembimbing
            // 
            this.txtpembimbing.Location = new System.Drawing.Point(396, 401);
            this.txtpembimbing.Name = "txtpembimbing";
            this.txtpembimbing.Size = new System.Drawing.Size(607, 31);
            this.txtpembimbing.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(123, 401);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(252, 29);
            this.label5.TabIndex = 16;
            this.label5.Text = "Pembimbing Industri : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(123, 322);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 29);
            this.label4.TabIndex = 15;
            this.label4.Text = "Bidang Usaha :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(123, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 29);
            this.label3.TabIndex = 14;
            this.label3.Text = "Alamat : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(123, 169);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 29);
            this.label2.TabIndex = 13;
            this.label2.Text = "Nama Perusahaan :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Swis721 BT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(152, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(835, 57);
            this.label1.TabIndex = 12;
            this.label1.Text = "DATA PRAKTIK KERJA LAPANGAN";
            // 
            // btnhapus
            // 
            this.btnhapus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhapus.Location = new System.Drawing.Point(869, 571);
            this.btnhapus.Name = "btnhapus";
            this.btnhapus.Size = new System.Drawing.Size(134, 51);
            this.btnhapus.TabIndex = 23;
            this.btnhapus.Text = "Hapus";
            this.btnhapus.UseVisualStyleBackColor = true;
            this.btnhapus.Click += new System.EventHandler(this.btnhapus_Click);
            // 
            // btnedit
            // 
            this.btnedit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnedit.Location = new System.Drawing.Point(704, 571);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(134, 51);
            this.btnedit.TabIndex = 24;
            this.btnedit.Text = "Edit";
            this.btnedit.UseVisualStyleBackColor = true;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // btntambah
            // 
            this.btntambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntambah.Location = new System.Drawing.Point(542, 571);
            this.btntambah.Name = "btntambah";
            this.btntambah.Size = new System.Drawing.Size(134, 51);
            this.btntambah.TabIndex = 25;
            this.btntambah.Text = "Tambah";
            this.btntambah.UseVisualStyleBackColor = true;
            this.btntambah.Click += new System.EventHandler(this.btntambah_Click);
            // 
            // btnkembali
            // 
            this.btnkembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnkembali.Location = new System.Drawing.Point(412, 1036);
            this.btnkembali.Name = "btnkembali";
            this.btnkembali.Size = new System.Drawing.Size(297, 51);
            this.btnkembali.TabIndex = 26;
            this.btnkembali.Text = "Kembali";
            this.btnkembali.UseVisualStyleBackColor = true;
            this.btnkembali.Click += new System.EventHandler(this.btnkembali_Click);
            // 
            // TabelData
            // 
            this.TabelData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TabelData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TabelData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TabelData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NamaPerusahaan,
            this.Alamat,
            this.BIdangUsaha,
            this.PembimbingIndustri,
            this.NoHP});
            this.TabelData.Location = new System.Drawing.Point(46, 669);
            this.TabelData.Name = "TabelData";
            this.TabelData.RowHeadersWidth = 82;
            this.TabelData.RowTemplate.Height = 33;
            this.TabelData.Size = new System.Drawing.Size(1028, 337);
            this.TabelData.TabIndex = 27;
            this.TabelData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TabelData_CellContentClick);
            // 
            // NamaPerusahaan
            // 
            this.NamaPerusahaan.HeaderText = "Nama Perusahaan";
            this.NamaPerusahaan.MinimumWidth = 10;
            this.NamaPerusahaan.Name = "NamaPerusahaan";
            // 
            // Alamat
            // 
            this.Alamat.HeaderText = "Alamat";
            this.Alamat.MinimumWidth = 10;
            this.Alamat.Name = "Alamat";
            // 
            // BIdangUsaha
            // 
            this.BIdangUsaha.HeaderText = "Bidang Usaha";
            this.BIdangUsaha.MinimumWidth = 10;
            this.BIdangUsaha.Name = "BIdangUsaha";
            // 
            // PembimbingIndustri
            // 
            this.PembimbingIndustri.HeaderText = "Pembimbing Industri";
            this.PembimbingIndustri.MinimumWidth = 10;
            this.PembimbingIndustri.Name = "PembimbingIndustri";
            // 
            // NoHP
            // 
            this.NoHP.HeaderText = "No. HP";
            this.NoHP.MinimumWidth = 10;
            this.NoHP.Name = "NoHP";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1121, 1128);
            this.Controls.Add(this.TabelData);
            this.Controls.Add(this.btnkembali);
            this.Controls.Add(this.btntambah);
            this.Controls.Add(this.btnedit);
            this.Controls.Add(this.btnhapus);
            this.Controls.Add(this.txtnohp);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtperusahaan);
            this.Controls.Add(this.txtalamat);
            this.Controls.Add(this.txtusaha);
            this.Controls.Add(this.txtpembimbing);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.TabelData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnohp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtperusahaan;
        private System.Windows.Forms.TextBox txtalamat;
        private System.Windows.Forms.TextBox txtusaha;
        private System.Windows.Forms.TextBox txtpembimbing;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnhapus;
        private System.Windows.Forms.Button btnedit;
        private System.Windows.Forms.Button btntambah;
        private System.Windows.Forms.Button btnkembali;
        private System.Windows.Forms.DataGridView TabelData;
        private System.Windows.Forms.DataGridViewTextBoxColumn NamaPerusahaan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Alamat;
        private System.Windows.Forms.DataGridViewTextBoxColumn BIdangUsaha;
        private System.Windows.Forms.DataGridViewTextBoxColumn PembimbingIndustri;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoHP;
    }
}

