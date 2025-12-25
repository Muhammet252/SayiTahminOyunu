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
    public partial class FrmOyun : Form
    {
        // SQL Bağlantısı
        SqlConnection baglanti = new SqlConnection("Server=.\\SQLEXPRESS;Initial Catalog=SayiTahminDB;Integrated Security=True;TrustServerCertificate=True");

        // Diğer formlardan gelen bilgiler için değişkenler (Artık FrmSecim hata vermeyecek)
        public int basamakSayisi;
        public string aktifKullanici;

        string hedefSayi = "";
        int puan = 100;

        // Kırmızı yanan (olmayan) sayıları hafızada tutmak için liste
        List<char> olmayanSayilar = new List<char>();
        public FrmOyun()
        {
            InitializeComponent();
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            SayiUret();
            SkorlariGetir();
            lblPuan.Text = "Puan: " + puan;
            this.Text = basamakSayisi + " Basamaklı Oyun - Oyuncu: " + aktifKullanici;




            KenarlariYuvarlat(panel1, 30);
            KenarlariYuvarlat(panel2, 30);
        }

        // --- TUŞ TAKIMI İÇİN ORTAK METOD ---
        private void Tus_Click(object sender, EventArgs e)
        {
            Button basilanTus = (Button)sender;
            // Eğer kutudaki sayı, basamak sayısından azsa eklemeye devam et
            if (txtTahmin.Text.Length < basamakSayisi)
            {
                txtTahmin.Text += basilanTus.Text;
            }
        }

        private void SayiUret()
        {
            Random rnd = new Random();
            hedefSayi = ""; // Sayıyı sıfırla

            // --- 1. BASAMAK (0 Olamaz) ---
            int ilkSayi = rnd.Next(1, 10); // 1 ile 9 arası
            hedefSayi += ilkSayi.ToString();

            // --- DİĞER BASAMAKLAR ---
            // Hedef sayı istediğimiz basamağa (3, 4 veya 5) ulaşana kadar döngü dönsün
            while (hedefSayi.Length < basamakSayisi)
            {
                int yeniSayi = rnd.Next(0, 10); // 0 ile 9 arası rastgele

                // KONTROL: Eğer ürettiğimiz bu sayı, hedefSayi'nın içinde YOKSA ekle
                // (Yani rakamlar farklı olsun)
                if (!hedefSayi.Contains(yeniSayi.ToString()))
                {
                    hedefSayi += yeniSayi.ToString();
                }
                // Eğer varsa (Contains true dönerse) hiçbir şey yapma, döngü başa döner ve yeni sayı dener.
            }

            // Test için alttaki satırı açarsan sayıyı önceden görürsün:
            // MessageBox.Show("Hile: " + hedefSayi);
        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            string tahmin = txtTahmin.Text;

            // Eksik sayı girdiyse uyarı ver
            if (tahmin.Length != basamakSayisi)
            {
                MessageBox.Show("Lütfen " + basamakSayisi + " basamaklı sayı girin.");
                return;
            }

            // Renkli kutucukları içine koyacağımız satır paneli
            FlowLayoutPanel satir = new FlowLayoutPanel();
            satir.Size = new Size(400, 40); // Genişlik ve yükseklik
            satir.FlowDirection = FlowDirection.LeftToRight;

            bool oyunuKazandi = true;

            for (int i = 0; i < basamakSayisi; i++)
            {
                Button kutu = new Button();
                kutu.Size = new Size(35, 35);
                kutu.Text = tahmin[i].ToString();
                kutu.FlatStyle = FlatStyle.Flat;
                kutu.ForeColor = Color.White;

                char girilenRakam = tahmin[i];
                char hedefRakam = hedefSayi[i];

                // --- RENK KURALLARI ---

                // 1. MAVİ: Daha önce olmayan sayı (kırmızı) olarak işaretlenmişse
                if (olmayanSayilar.Contains(girilenRakam))
                {
                    kutu.BackColor = Color.Blue;
                    oyunuKazandi = false; // Yanlış tahmin
                }
                // 2. YEŞİL: Sayı var VE yeri doğru
                else if (girilenRakam == hedefRakam)
                {
                    kutu.BackColor = Color.Green;
                }
                // 3. SARI: Sayı var AMA yeri yanlış
                else if (hedefSayi.Contains(girilenRakam))
                {
                    kutu.BackColor = Color.Orange; // Sarı okunaksız oluyor, turuncu yaptım
                    oyunuKazandi = false;
                }
                // 4. KIRMIZI: Sayı hiç yok
                else
                {
                    kutu.BackColor = Color.Red;
                    if (!olmayanSayilar.Contains(girilenRakam))
                    {
                        olmayanSayilar.Add(girilenRakam); // Listeye ekle
                    }
                    oyunuKazandi = false;
                }

                satir.Controls.Add(kutu); // Kutuyu satıra ekle
            }

            // Satırı ana panele ekle
            flowSonuc.Controls.Add(satir);

            // Tahmin kutusunu temizle
            txtTahmin.Text = "";

            if (oyunuKazandi)
            {
                MessageBox.Show("TEBRİKLER! Bildiniz. Puanınız: " + puan);
                SkorKaydet();
                SkorlariGetir();
                btnTahminEt.Enabled = false; // Butonu kilitle
            }
            else
            {
                puan -= 10;
                lblPuan.Text = "Puan: " + puan;
                if (puan <= 0)
                {
                    MessageBox.Show("Kaybettiniz! Doğru Sayı: " + hedefSayi);
                    btnTahminEt.Enabled = false;
                }
            }
        }
        private void SkorKaydet()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Insert into Scores (Username, Score, Difficulty) values (@p1,@p2,@p3)", baglanti);
            komut.Parameters.AddWithValue("@p1", aktifKullanici);
            komut.Parameters.AddWithValue("@p2", puan);
            komut.Parameters.AddWithValue("@p3", basamakSayisi);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        private void SkorlariGetir()
        {
            // Sadece şu anki zorluk seviyesindeki (3, 4 veya 5) en yüksek 10 skoru getir
            SqlDataAdapter da = new SqlDataAdapter("Select Top 10 Username, Score From Scores Where Difficulty=" + basamakSayisi + " Order By Score Desc", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridSkor.DataSource = dt;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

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

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Label'ı sola doğru 5 piksel kaydır
            label1.Left = label1.Left - 5;

            // Eğer yazının tamamı soldan çıkıp kaybolursa (Right < 0 demek, sağ ucu 0'ın altına indi demek)
            if (label1.Right < 0)
            {
                // Yazıyı formun en sağına geri ışınla
                label1.Left = this.Width;
            }
        }
    }

}
