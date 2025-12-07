using Perpustakaan.Controller;
using System;
using System.Windows.Forms;

namespace Perpustakaan.View
{
    public partial class DataPeminjaman : Form
    {
        PeminjamanController controller;

        public DataPeminjaman()
        {
            InitializeComponent();
            controller = new PeminjamanController();

            // Wire events
            this.Load += DataPeminjaman_Load;
            this.btn_back.Click += btn_back_Click;
            this.btn_save.Click += btn_add_Click; // btn_save used as Add
        }

        private void DataPeminjaman_Load(object sender, EventArgs e)
        {
            ShowTable();
        }

        // Designer uses this name; implement as alias
        private void DataPeminjaman_Load_1(object sender, EventArgs e)
        {
            ShowTable();
        }

        // Public so other forms can call it
        public void ShowTable()
        {
            try
            {
                dgv_peminjaman.DataSource = controller.TampilPeminjaman();
                dgv_peminjaman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data peminjaman: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Peminjama form = new Peminjama(this);
            form.Show();
            this.Hide();
        }
    }
}
