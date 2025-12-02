using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace HalamanPerusahaanDataPKL
{
    public partial class Form1 : Form
    {
        int barisDipilih = -1;

        private void Form1_Load(object sender, EventArgs e)
        {
            TabelData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TabelData.MultiSelect = false;
        }
        
        public Form1()
        {
            InitializeComponent();
        }

        private void TabelData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < TabelData.Rows.Count)
            {
                if (e.RowIndex < 0) return; // klik header = ignore

                txtperusahaan.Text = TabelData.Rows[e.RowIndex].Cells[0].Value?.ToString();
                txtalamat.Text = TabelData.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtusaha.Text = TabelData.Rows[e.RowIndex].Cells[2].Value?.ToString();
                txtpembimbing.Text = TabelData.Rows[e.RowIndex].Cells[3].Value?.ToString();
                txtnohp.Text = TabelData.Rows[e.RowIndex].Cells[4].Value?.ToString();
            }
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            TabelData.Rows.Add(
            txtperusahaan.Text,
            txtalamat.Text,
            txtusaha.Text,
            txtpembimbing.Text,
            txtnohp.Text
    );

            MessageBox.Show("Data berhasil ditambahkan!");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (TabelData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang mau diedit!");
                return;
            }

            int index = TabelData.SelectedRows[0].Index;

            TabelData.Rows[index].Cells[0].Value = txtperusahaan.Text;
            TabelData.Rows[index].Cells[1].Value = txtalamat.Text;
            TabelData.Rows[index].Cells[2].Value = txtusaha.Text;
            TabelData.Rows[index].Cells[3].Value = txtpembimbing.Text;
            TabelData.Rows[index].Cells[4].Value = txtnohp.Text;

            MessageBox.Show("Data berhasil diupdate!");
        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (TabelData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang mau dihapus!");
                return;
            }

            int index = TabelData.SelectedRows[0].Index;

            // Cegah error jika baris terakhir (new row)
            if (index == TabelData.Rows.Count - 1)
            {
                MessageBox.Show("Tidak bisa menghapus baris kosong!");
                return;
            }

            TabelData.Rows.RemoveAt(index);
        }

        void ClearForm()
        {
            txtperusahaan.Clear();
            txtalamat.Clear();
            txtusaha.Clear();
            txtpembimbing.Clear();
            txtnohp.Clear();
        }

        private void btnkembali_Click(object sender, EventArgs e)
        {
            
        }
    }
}
