using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;

namespace SayiTahminOyunu
{
    public partial class FrmKayit : Form
    {
        // SQL Bağlantısı
        SqlConnection baglanti = new SqlConnection("Server=.\\SQLEXPRESS;Initial Catalog=SayiTahminDB;Integrated Security=True;TrustServerCertificate=True");
        public FrmKayit()
        {
            InitializeComponent();
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {
            KenarlariYuvarlat(panel1, 30);
            KenarlariYuvarlat(txtKytAd, 20);
            KenarlariYuvarlat(txtKytSifre, 20);
            KenarlariYuvarlat(btnKaydet, 20);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                // 1. Kontrol: Bu isimde biri zaten var mı?
                SqlCommand kontrol = new SqlCommand("Select Count(*) From Users where Username=@p1", baglanti);
                kontrol.Parameters.AddWithValue("@p1", txtKytAd.Text);

                // Sonucu sayı olarak alıyoruz (0 veya 1)
                int sayi = Convert.ToInt32(kontrol.ExecuteScalar());

                if (sayi > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış. Başka bir isim deneyin.");
                }
                else
                {
                    // 2. İşlem: Yoksa kaydet
                    SqlCommand komut = new SqlCommand("Insert into Users (Username,Password) values (@p1,@p2)", baglanti);
                    komut.Parameters.AddWithValue("@p1", txtKytAd.Text);
                    komut.Parameters.AddWithValue("@p2", txtKytSifre.Text);
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kayıt Başarılı! Giriş ekranına yönlendiriliyorsunuz.");

                    // Giriş ekranına geri dön
                    FrmGiris frm = new FrmGiris();
                    frm.Show();
                    this.Close(); // Bu formu kapat
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close(); // Bağlantıyı her durumda kapat
            }
        }






















        private void KenarlariYuvarlat(Control nesne, int ovalLik)
        {
            GraphicsPath p = new GraphicsPath();
            p.StartFigure();

            // Sol Üst Köşe
            p.AddArc(new Rectangle(0, 0, ovalLik, ovalLik), 180, 90);
            // Sağ Üst Köşe
            p.AddArc(new Rectangle(nesne.Width - ovalLik, 0, ovalLik, ovalLik), 270, 90);
            // Sağ Alt Köşe
            p.AddArc(new Rectangle(nesne.Width - ovalLik, nesne.Height - ovalLik, ovalLik, ovalLik), 0, 90);
            // Sol Alt Köşe
            p.AddArc(new Rectangle(0, nesne.Height - ovalLik, ovalLik, ovalLik), 90, 90);

            p.CloseFigure();
            nesne.Region = new Region(p);
        }
    }
}
