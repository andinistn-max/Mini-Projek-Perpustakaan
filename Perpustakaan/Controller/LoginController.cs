using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Perpustakaan.Controller
{
    internal class LoginController : Model.Connection
    {
        public bool Login(string username, string password)
        {
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    if (conn.State != System.Data.ConnectionState.Open)
                        conn.Open(); // pastikan koneksi terbuka

                    string query = "SELECT * FROM ADMIN WHERE username=@username AND password=@password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                                return true; // login berhasil
                        }
                    }
                }

                return false; // login gagal
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login gagal: " + ex.Message);
                return false;
            }
        }
    }
}
