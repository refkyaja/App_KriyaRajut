using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_KriyaRajut
{
    public partial class FormUtama : Form
    {
        public FormUtama()
        {
            InitializeComponent();
        }

        // Menu Data Siswa diklik
        private void dataSiswaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Membuat objek form anak
            FormSiswa frmSiswa = new FormSiswa();

            // Menentukan induknya (MDI Parent)
            frmSiswa.MdiParent = this;

            // Menampilkan form
            frmSiswa.Show();
        }

        // Menu Exit
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin keluar dari aplikasi?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Tutup semua form terlebih dahulu
                foreach (Form form in Application.OpenForms)
                {
                    if (form != this) // Jangan tutup form utama dulu
                    {
                        form.Close();
                    }
                }
            }

            // Tutup aplikasi
            Application.Exit();

            // Atau jika ingin lebih clean:
            // Environment.Exit(0);
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void FormUtama_Load(object sender, EventArgs e)
        {
            // Mengisi teks ke dalam StatusLabel yang sudah dibuat tadi
            // DateTime.Now.ToString() akan mengambil tanggal & jam sistem sekarang
            lblStatus.Text = "Status: Siap | User: Admin | Waktu: " + DateTime.Now.ToString();
        }
    }
}
