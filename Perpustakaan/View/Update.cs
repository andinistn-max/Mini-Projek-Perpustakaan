using Perpustakaan.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perpustakaan.View
{
    public partial class Update : Form
    {
        BukuController bukuController;
        ValidationController validationController;

        public Update()
        {
            bukuController = new BukuController();
            validationController = new ValidationController();
            InitializeComponent();
        }

        private void Update_Load(object sender, EventArgs e)
        {
            txt_upid.MaxLength = 5;
            txt_upjudul.MaxLength = 50;
            txt_uppenulis.MaxLength = 30;
            txt_upcategori.MaxLength = 20;
            txt_upstok.MaxLength = 5;
        }

        // =================== BUTTON SAVE UPDATE =================== //
        private void btn_upsave_Click(object sender, EventArgs e)
        {
            // Validasi input ID
            if (!validationController.ValidationID(txt_upid.Text))
                return;

            // Validasi Judul Buku
            if (!validationController.ValidationTitle(txt_upjudul.Text))
                return;

            // Validasi Penulis
            if (!validationController.ValidationAuthor(txt_uppenulis.Text))
                return;

            // Validasi Kategori
            if (!validationController.ValidationCategory(txt_upcategori.Text))
                return;

            // Validasi Stok
            if (!validationController.ValidationStock(txt_upstok.Text))
                return;

            // Validasi gambar
            if (pictureBox_buku.Image == null)
            {
                MessageBox.Show("Silakan upload foto buku!");
                return;
            }

            // Convert gambar ke byte[]
            MemoryStream memori = new MemoryStream();
            pictureBox_buku.Image.Save(memori, pictureBox_buku.Image.RawFormat);
            byte[] img = memori.ToArray();

            try
            {
                bukuController.UpdateBuku(
                    txt_upid.Text,
                    txt_upjudul.Text,
                    txt_uppenulis.Text,
                    txt_upcategori.Text,
                    Convert.ToInt32(txt_upstok.Text),
                    img
                );

                MessageBox.Show("Data buku berhasil diperbarui!");

                // Reset form
                txt_upid.Text = "";
                txt_upjudul.Text = "";
                txt_uppenulis.Text = "";
                txt_upcategori.Text = "";
                txt_upstok.Text = "";
                pictureBox_buku.Image = null;

                // Kembali ke daftar buku
                DataBuku form = new DataBuku();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update buku: " + ex.Message);
            }
        }

        // =================== BUTTON BACK =================== //
        private void btn_upback_Click(object sender, EventArgs e)
        {
            DataBuku form = new DataBuku();
            form.Show();
            this.Hide();
        }

        // =================== BUTTON UPLOAD FOTO =================== //
        private void btn_upupload_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Photo (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                pictureBox_buku.Image = Image.FromFile(opf.FileName);
            }
        }
    }
}
