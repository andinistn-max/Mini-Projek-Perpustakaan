using Perpustakaan.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perpustakaan.View
{
    public partial class Peminjama : Form
    {
        PeminjamanController controller = new PeminjamanController();
        private DataPeminjaman parentForm;

        public Peminjama()
        {
            InitializeComponent();
            // Ensure buttons are wired in case designer did not wire back
            this.btn_back.Click += btn_back_Click;
            // btn_save already wired in designer but safe to attach again
            this.btn_save.Click += btn_save_Click;
        }

        // Overload constructor to accept parent DataPeminjaman
        public Peminjama(DataPeminjaman parent) : this()
        {
            parentForm = parent;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txt_judul_TextChanged(object sender, EventArgs e)
        {

        }

        private void Peminjama_Load(object sender, EventArgs e)
        {
            // Set sensible defaults for date pickers
            try
            {
                dtp_pinjam.Value = DateTime.Now.Date;
                dtp_kembali.Value = DateTime.Now.Date.AddDays(7);
            }
            catch
            {
                // ignore if not available at design-time
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            // Basic validation
            string borrower = txt_namap.Text.Trim();
            string bookTitle = txt_buku.Text.Trim();
            DateTime borrowDate = dtp_pinjam.Value.Date;
            DateTime returnDate = dtp_kembali.Value.Date;

            if (string.IsNullOrEmpty(borrower))
            {
                MessageBox.Show("Nama peminjam tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_namap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(bookTitle))
            {
                MessageBox.Show("Judul buku tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_buku.Focus();
                return;
            }

            if (returnDate < borrowDate)
            {
                MessageBox.Show("Tanggal kembali tidak boleh sebelum tanggal pinjam!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtp_kembali.Focus();
                return;
            }

            // Call controller to insert
            bool success = controller.AddPeminjaman(borrower, bookTitle, borrowDate, returnDate);

            if (success)
            {
                MessageBox.Show("Data peminjaman berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear inputs and reset dates
                txt_namap.Clear();
                txt_buku.Clear();
                dtp_pinjam.Value = DateTime.Now.Date;
                dtp_kembali.Value = DateTime.Now.Date.AddDays(7);

                // If opened from DataPeminjaman, refresh and return to it
                if (parentForm != null)
                {
                    parentForm.ShowTable();
                    parentForm.Show();
                    this.Hide();
                    return;
                }

                // Otherwise, open DataPeminjaman and refresh
                DataPeminjaman dp = new DataPeminjaman();
                dp.Show();
                dp.ShowTable();
                this.Hide();
            }
            else
            {
                // Failure messages already shown by controller
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            // If opened from DataPeminjaman, return to it; otherwise Dashboard
            if (parentForm != null)
            {
                parentForm.Show();
                this.Hide();
                return;
            }

            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
