using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace App_KriyaRajut
{
    public partial class FormSiswa : Form
    {
        // KONEKSI MYSQL
        MySqlConnection conn = new MySqlConnection(
            "server=localhost;database=kriyarajut;uid=root;pwd=;"
        );

        public FormSiswa()
        {
            InitializeComponent();
        }

        // ================= LOAD FORM =================
        private void txtnama_Load(object sender, EventArgs e)
        {
            TampilData();
            Bersih();
        }

        // ================= METHOD =================
        void TampilData()
        {
            try
            {
                conn.Open();
                MySqlDataAdapter da =
                    new MySqlDataAdapter("SELECT * FROM siswa", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSiswa.DataSource = dt;

                // Set AutoGenerateColumns ke true biar otomatis baca dari database
                dgvSiswa.AutoGenerateColumns = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error TampilData: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        void Bersih()
        {
            txtID.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txtTelepon.Clear();
            cbKursus.SelectedIndex = -1;
            txtID.Focus();
        }

        // ================= BUTTON =================

        // SIMPAN
        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO siswa (ID_Siswa, Nama_Siswa, Alamat, Telepon, Jenis_Kursus) " +
                    "VALUES (@id, @nama, @alamat, @telp, @kursus)", conn); // Tentukan kolom eksplisit

                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelepon.Text);
                cmd.Parameters.AddWithValue("@kursus", cbKursus.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan");

                TampilData();
                Bersih();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // UBAH
        private void btnUbah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                // PERBAIKAN QUERY: Gunakan nama kolom yang benar
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE siswa SET " +
                    "Nama_Siswa = @nama, " +
                    "Alamat = @alamat, " +
                    "Telepon = @telp, " +
                    "Jenis_Kursus = @kursus " +
                    "WHERE ID_Siswa = @id", conn);

                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@telp", txtTelepon.Text);
                cmd.Parameters.AddWithValue("@kursus", cbKursus.Text);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Data berhasil diubah");
                    TampilData();
                    Bersih();
                }
                else
                {
                    MessageBox.Show("Data tidak ditemukan. Pastikan ID benar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error update: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // HAPUS
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Yakin hapus data?", "Konfirmasi",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM siswa WHERE ID_Siswa = @id", conn); // PERBAIKAN
                    cmd.Parameters.AddWithValue("@id", txtID.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus");
                        TampilData();
                        Bersih();
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        // BATAL
        private void btnBatal_Click(object sender, EventArgs e)
        {
            Bersih();
        }

        // ================= EVENT TAMBAHAN (WAJIB ADA) =================
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void cbKursus_SelectedIndexChanged(object sender, EventArgs e) { }

        private void dgvSiswa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSiswa.Rows[e.RowIndex];

                // PERBAIKAN DISINI: Gunakan nama kolom sesuai database
                txtID.Text = row.Cells["ID_Siswa"].Value?.ToString() ?? "";
                txtNama.Text = row.Cells["Nama_Siswa"].Value?.ToString() ?? "";
                txtAlamat.Text = row.Cells["Alamat"].Value?.ToString() ?? "";
                txtTelepon.Text = row.Cells["Telepon"].Value?.ToString() ?? "";
                cbKursus.Text = row.Cells["Jenis_Kursus"].Value?.ToString() ?? "";
            }
        }

    }
}
