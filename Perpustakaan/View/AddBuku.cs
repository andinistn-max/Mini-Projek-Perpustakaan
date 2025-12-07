using Perpustakaan.Controller;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Perpustakaan.View
{
    public partial class AddBuku : Form
    {
        BukuController bukuController;
        ValidationController validationController;
        DataBuku parentForm; // referensi ke DataBuku

        // Constructor default
        public AddBuku()
        {
            InitializeComponent();
            bukuController = new BukuController();
            validationController = new ValidationController();
        }

        // Constructor baru untuk menerima referensi DataBuku
        public AddBuku(DataBuku parent)
        {
            InitializeComponent();
            bukuController = new BukuController();
            validationController = new ValidationController();
            parentForm = parent; // simpan referensi
        }

        private void AddBuku_Load(object sender, EventArgs e)
        {
            txt_id.MaxLength = 3;
            txt_judul.MaxLength = 50;
            txt_penulis.MaxLength = 30;
            txt_categori.MaxLength = 20;
            txt_stok.MaxLength = 5;
        }

        // =================== BUTTON SIMPAN =================== //
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!validationController.ValidationID(txt_id.Text)) return;
            if (!validationController.ValidationTitle(txt_judul.Text)) return;
            if (!validationController.ValidationAuthor(txt_penulis.Text)) return;
            if (!validationController.ValidationCategory(txt_categori.Text)) return;
            if (!validationController.ValidationStock(txt_stok.Text)) return;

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
                // Simpan gambar ke folder images
                string imagesPath = Path.Combine(Application.StartupPath, "images");
                if (!Directory.Exists(imagesPath)) Directory.CreateDirectory(imagesPath);
                string fileName = txt_judul.Text + ".jpg";
                string filePath = Path.Combine(imagesPath, fileName);
                pictureBox_buku.Image.Save(filePath);

                bukuController.AddBuku(
                    txt_judul.Text,
                    txt_penulis.Text,
                    txt_categori.Text,
                    Convert.ToInt32(txt_stok.Text),
                    img
                );

                MessageBox.Show("Buku berhasil ditambahkan!");

                // Reset input
                txt_id.Text = "";
                txt_judul.Text = "";
                txt_penulis.Text = "";
                txt_categori.Text = "";
                txt_stok.Text = "";
                pictureBox_buku.Image = null;

                // Refresh DataBuku
                parentForm?.ShowTable();

                // Kembali ke daftar buku
                this.Hide();
                parentForm?.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan buku: " + ex.Message);
            }
        }

        // =================== BUTTON BACK =================== //
        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();
            parentForm?.Show();
        }

        // =================== BUTTON UPLOAD FOTO =================== //
        private void btn_upload_Click(object sender, EventArgs e)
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
