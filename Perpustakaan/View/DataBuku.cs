using MySql.Data.MySqlClient;
using Perpustakaan.Controller;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Perpustakaan.View
{
    public partial class DataBuku : Form
    {
        BukuController bukuController;

        public DataBuku()
        {
            InitializeComponent();
            bukuController = new BukuController();

            // Wire search events in case designer didn't
            this.txt_search.TextChanged += txt_search_TextChanged;
            this.btn_search.Click += btn_search_Click;
            this.btn_back.Click += btn_back_Click;
        }

        // =========================== FORM LOAD =========================== //
        private void DataBuku_Load(object sender, EventArgs e)
        {
            ShowTable(); // panggil method ShowTable
        }

        // =========================== SHOW TABLE =========================== //
        public bool ShowTable()
        {
            dgv_buku.DataSource = bukuController.TampilBuku();
            dgv_buku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Kolom gambar (index 5)
            if (dgv_buku.Columns.Count > 5 && dgv_buku.Columns[5] is DataGridViewImageColumn imageColumn)
            {
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            dgv_buku.RowTemplate.Height = 120;
            foreach (DataGridViewRow row in dgv_buku.Rows)
            {
                row.Height = 120;
            }

            if (dgv_buku.Columns.Count > 5)
            {
                dgv_buku.Columns[5].Width = 150;
            }

            return true;
        }

        // =========================== ADD BUKU =========================== //
        private void btn_add_Click(object sender, EventArgs e)
        {
            AddBuku add = new AddBuku(this);
            add.Show();
            this.Hide();
        }

        // =========================== UPDATE BUKU =========================== //
        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dgv_buku.CurrentRow == null)
            {
                MessageBox.Show("Pilih data terlebih dahulu!");
                return;
            }

            Update update = new Update();

            update.txt_upid.Text = dgv_buku.CurrentRow.Cells[0].Value?.ToString();
            update.txt_upjudul.Text = dgv_buku.CurrentRow.Cells[1].Value?.ToString();
            update.txt_uppenulis.Text = dgv_buku.CurrentRow.Cells[2].Value?.ToString();
            update.txt_upcategori.Text = dgv_buku.CurrentRow.Cells[3].Value?.ToString();
            update.txt_upstok.Text = dgv_buku.CurrentRow.Cells[4].Value?.ToString();

            // Gambar
            var value = dgv_buku.CurrentRow.Cells[5].Value;
            if (value != null && value != DBNull.Value)
            {
                byte[] imageData = (byte[])value;
                MemoryStream ms = new MemoryStream(imageData);
                update.pictureBox_buku.Image = Image.FromStream(ms);
            }
            else
            {
                update.pictureBox_buku.Image = null;
            }

            update.ShowDialog();
            this.Hide();
        }

        // =========================== DELETE BUKU =========================== //
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dgv_buku.CurrentRow == null)
            {
                MessageBox.Show("Pilih data terlebih dahulu!");
                return;
            }

            string deleteID = dgv_buku.CurrentRow.Cells[0].Value.ToString();

            var confirm = MessageBox.Show("Yakin ingin menghapus buku ini?","Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            bool deleted = bukuController.DeleteBuku(deleteID);
            if (deleted)
            {
                ShowTable(); // panggil method ShowTable
                MessageBox.Show("Buku berhasil dihapus");
            }
            else
            {
                // If deletion failed, controller already showed a message explaining why.
                // Refresh table to reflect actual state.
                ShowTable();
            }
        }

        // =========================== SEARCH =========================== //
        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            // Jika kosong, tampilkan semua
            if (string.IsNullOrWhiteSpace(txt_search.Text))
            {
                ShowTable();
                return;
            }

            try
            {
                dgv_buku.DataSource = bukuController.Search(txt_search.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pencarian gagal: " + ex.Message);
            }
        }

        // Tombol search tambahan (klik)
        private void btn_search_Click(object sender, EventArgs e)
        {
            txt_search_TextChanged(sender, e);
        }

        // Back button
        private void btn_back_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
