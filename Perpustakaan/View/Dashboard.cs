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
        public partial class Dashboard : Form
        {
            public Dashboard()
            {
                InitializeComponent();
            }

            private void Dashboard_Load(object sender, EventArgs e)
            {
                // Opsional: inisialisasi form atau data saat dashboard dibuka
            }

            // ====================== KELOLA BUKU ====================== //
            private void btn_buku_Click(object sender, EventArgs e)
            {
                DataBuku dataBukuForm = new DataBuku();
                dataBukuForm.Show();
                this.Hide(); // sembunyikan dashboard
            }

            // ====================== INPUT PEMINJAMAN (sebelumnya Data Peminjaman) ====================== //
            private void btn_peminjaman_Click(object sender, EventArgs e)
            {
                Peminjama peminjamanForm = new Peminjama();
                peminjamanForm.Show();
                this.Hide(); // sembunyikan dashboard
            }

            // ====================== DATA PEMINJAMAN (sebelumnya Riwayat) ====================== //
            private void btn_pinjam_Click(object sender, EventArgs e)
            {
                DataPeminjaman dataPeminjamanForm = new DataPeminjaman();
                dataPeminjamanForm.Show();
                this.Hide();
            }

            // ====================== LOGOUT ====================== //
            private void btn_logout_Click(object sender, EventArgs e)
            {
                Login loginForm = new Login();
                loginForm.Show();
                this.Hide(); // sembunyikan dashboard
            }
        }
    }
