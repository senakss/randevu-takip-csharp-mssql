using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RandevuTakip
{
    public partial class RandevuForm : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=RandevuTakipDB;Trusted_Connection=True;";

        public RandevuForm()
        {
            InitializeComponent();
            RandevulariListele();
        }

        private void RandevulariListele()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT r.RandevuID, d.AdSoyad, d.Telefon, r.TarihSaat, r.Aciklama, r.Durum
                                 FROM Randevular r
                                 INNER JOIN Danisanlar d ON r.DanisanID = d.DanisanID
                                 ORDER BY r.TarihSaat ASC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevular.DataSource = dt;
            }
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Randevular (DanisanID, TarihSaat, Aciklama)
                                 VALUES (@DanisanID, @TarihSaat, @Aciklama)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DanisanID", Convert.ToInt32(cmbDanisan.SelectedValue));
                    cmd.Parameters.AddWithValue("@TarihSaat", dtpTarih.Value);
                    cmd.Parameters.AddWithValue("@Aciklama", txtAciklama.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Randevu başarıyla oluşturuldu.");
            RandevulariListele();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvRandevular.CurrentRow.Cells["RandevuID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Randevular SET Durum = 'İptal' WHERE RandevuID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
            RandevulariListele();
        }
    }
}
