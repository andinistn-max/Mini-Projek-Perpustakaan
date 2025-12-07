using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perpustakaan.Controller
{
    internal class BukuController : Model.Connection
    {
        /// ======================= MENAMPILKAN DATA ====================\\\
        public DataTable TampilBuku()
        {
            DataTable data = new DataTable();
            try
            {
                string query = "SELECT * FROM books";
                da = new MySqlDataAdapter(query, GetConn());
                da.Fill(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data buku: " + ex.Message);
            }
            return data;
        }

        /// ======================= INPUT DATA ====================\\\
        public void AddBuku(string title, string author, string category, int stock, byte[] foto)
        {
            string query = "INSERT INTO books (title, author, category, stock, photo) VALUES (@title, @author, @category, @stock, @photo)";
            try
            {
                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@author", author);
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.Add("@photo", MySqlDbType.LongBlob).Value = foto;

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tambah buku gagal: " + ex.Message);
            }
        }

        /// ======================= UPDATE DATA ====================\\\
        public void UpdateBuku(string id, string title, string author, string category, int stock, byte[] foto)
        {
            string query = "UPDATE books SET title=@title, author=@author, category=@category, stock=@stock, photo=@photo WHERE id=@id";
            try
            {
                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@author", author);
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.Add("@photo", MySqlDbType.LongBlob).Value = foto;

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update buku gagal: " + ex.Message);
            }
        }

        /// ======================= DELETE DATA ====================\\\
        // Return true when deletion succeeded
        public bool DeleteBuku(string id)
        {
            string query = "DELETE FROM books WHERE id=@id";
            try
            {
                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@id", id);
                int affected = cmd.ExecuteNonQuery();
                return affected > 0;
            }
            catch (MySqlException ex)
            {
                // MySQL error 1451: Cannot delete or update a parent row: a foreign key constraint fails
                if (ex.Number == 1451)
                {
                    MessageBox.Show("Hapus buku gagal: Buku sedang direferensi di tabel peminjaman. Hapus data peminjaman terkait terlebih dahulu.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Hapus buku gagal: " + ex.Message);
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hapus buku gagal: " + ex.Message);
                return false;
            }
        }

        /// ======================= SEARCH ====================\\\
        public DataTable Search(string keyword)
        {
            DataTable data = new DataTable();
            string query = "SELECT * FROM books WHERE CONCAT(id, title, author, category) LIKE @search";

            try
            {
                cmd = new MySqlCommand(query, GetConn());
                cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");

                da = new MySqlDataAdapter(cmd);
                da.Fill(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pencarian gagal: " + ex.Message);
            }

            return data;
        }
    }
}
