using System;
using System.Data.SqlClient; // SQL kütüphanesini ekledik
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace SayiTahminOyunu
{
    public partial class FrmGiris : Form
    {
        // SQL Baðlantý adresi.
        // DÝKKAT: Kendi bilgisayarýnda çalýþmazsa "Data Source" kýsmýný kontrol etmeliyiz.
        // Genelde "Data Source=.;" veya "Data Source=DESKTOP-XXXX;" veya "Data Source=.\SQLEXPRESS" olur.
        SqlConnection baglanti = new SqlConnection("Server=.\\SQLEXPRESS;Initial Catalog=SayiTahminDB;Integrated Security=True;TrustServerCertificate=True");
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            KenarlariYuvarlat(panel1, 30);
            KenarlariYuvarlat(txtAd, 20);
            KenarlariYuvarlat(txtSifre, 20);
            KenarlariYuvarlat(btnGiris, 20);
            KenarlariYuvarlat(btnKayitOl, 20);



            this.Text = "Sayý Tahmin Oyunu - Ýyi Eðlenceler       ";
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // Kayýt ol formunu açar
            FrmKayit frm = new FrmKayit();
            frm.Show();
            this.Hide(); // Bu formu gizle
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            baglanti.Open(); // Baðlantýyý aç
            // Veritabanýnda bu isim ve þifre var mý kontrol et
            SqlCommand komut = new SqlCommand("Select * From Users where Username=@p1 and Password=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // Eðer okuma baþarýlýysa (yani böyle biri varsa)
            {
                // Seçim ekranýna git
                FrmSecim frm = new FrmSecim();
                frm.kullaniciAdi = txtAd.Text; // Ýsmi diðer forma taþýyacaðýz (Hata verirse korkma, FrmSecim'de düzelteceðiz)
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalý Kullanýcý Adý veya Þifre!");
            }
            baglanti.Close(); // Baðlantýyý kapat
        }


























        private void KenarlariYuvarlat(Control nesne, int ovalLik)
        {
            GraphicsPath p = new GraphicsPath();
            p.StartFigure();

            // Sol Üst Köþe
            p.AddArc(new Rectangle(0, 0, ovalLik, ovalLik), 180, 90);
            // Sað Üst Köþe
            p.AddArc(new Rectangle(nesne.Width - ovalLik, 0, ovalLik, ovalLik), 270, 90);
            // Sað Alt Köþe
            p.AddArc(new Rectangle(nesne.Width - ovalLik, nesne.Height - ovalLik, ovalLik, ovalLik), 0, 90);
            // Sol Alt Köþe
            p.AddArc(new Rectangle(0, nesne.Height - ovalLik, ovalLik, ovalLik), 90, 90);

            p.CloseFigure();
            nesne.Region = new Region(p);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Mevcut baþlýk yazýsýný alýyoruz
            string yazi = this.Text;

            // Mantýk: Ýlk harfi kesip, cümlenin en sonuna yapýþtýrýyoruz.
            // Örnek: "OYUN" -> "YUN O" -> "UN OY" ...
            this.Text = yazi.Substring(1) + yazi.Substring(0, 1);
        }
    }
}
