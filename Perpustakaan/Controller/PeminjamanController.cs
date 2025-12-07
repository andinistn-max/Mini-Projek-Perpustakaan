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
    internal class PeminjamanController : Model.Connection
    {
        /// ======================= MENAMPILKAN DATA PEMINJAMAN ====================\\\
        public DataTable TampilPeminjaman()
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    string query = @"SELECT borrowings.id, borrower_name, books.title AS book_title, borrow_date, return_date
                                     FROM borrowings
                                     INNER JOIN books ON borrowings.book_id = books.id";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data peminjaman: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        /// ======================= MENAMPILKAN HISTORY PEMINJAMAN ====================\\\
        public DataTable TampilHistory()
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    string query = @"SELECT borrowing_history.id, borrowing_history.borrower_name, books.title AS book_title,
                                            borrowing_history.borrow_date, borrowing_history.return_date, borrowing_history.STATUS, borrowing_history.notes
                                     FROM borrowing_history
                                     INNER JOIN books ON borrowing_history.book_id = books.id";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        /// ======================= TAMBAH PEMINJAMAN ====================\\\
        /// Returns true if inserted and stock decremented
        public bool AddPeminjaman(string borrowerName, string bookTitle, DateTime borrowDate, DateTime returnDate)
        {
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    using (MySqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // Ambil book_id dan stock dari judul buku
                            string getBookQuery = "SELECT id, stock FROM books WHERE title=@title LIMIT 1";
                            int bookId = 0;
                            int stock = 0;

                            using (MySqlCommand cmd = new MySqlCommand(getBookQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@title", bookTitle);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        bookId = reader.GetInt32("id");
                                        stock = reader.GetInt32("stock");
                                    }
                                    else
                                    {
                                        MessageBox.Show("Buku tidak ditemukan di database!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        trans.Rollback();
                                        return false;
                                    }
                                }
                            }

                            if (stock <= 0)
                            {
                                MessageBox.Show("Stok buku habis, tidak dapat dipinjam.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                trans.Rollback();
                                return false;
                            }

                            // Insert ke tabel borrowings
                            string insertQuery = @"INSERT INTO borrowings (borrower_name, book_id, borrow_date, return_date)
                                                   VALUES (@borrower, @bookId, @borrowDate, @returnDate)";

                            using (MySqlCommand cmdInsert = new MySqlCommand(insertQuery, conn, trans))
                            {
                                cmdInsert.Parameters.AddWithValue("@borrower", borrowerName);
                                cmdInsert.Parameters.AddWithValue("@bookId", bookId);
                                cmdInsert.Parameters.AddWithValue("@borrowDate", borrowDate.ToString("yyyy-MM-dd"));
                                cmdInsert.Parameters.AddWithValue("@returnDate", returnDate.ToString("yyyy-MM-dd"));

                                cmdInsert.ExecuteNonQuery();
                            }

                            // Kurangi stock buku
                            string updateStock = "UPDATE books SET stock = stock - 1 WHERE id = @id";
                            using (MySqlCommand cmdUpdate = new MySqlCommand(updateStock, conn, trans))
                            {
                                cmdUpdate.Parameters.AddWithValue("@id", bookId);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            trans.Commit();
                            return true;
                        }
                        catch (Exception exTrans)
                        {
                            try { trans.Rollback(); } catch { }
                            MessageBox.Show("Gagal menambahkan peminjaman: " + exTrans.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan peminjaman: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
