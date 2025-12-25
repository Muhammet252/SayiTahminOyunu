
using System.Drawing.Drawing2D;
namespace SayiTahminOyunu
{
    public partial class FrmSecim : Form
    {
        // İşte ilk formda hata veren değişken bu. 
        // Bunu buraya yazdığımız için artık hata vermeyecek.
        public string kullaniciAdi;
        public FrmSecim()
        {
            InitializeComponent();
        }
        // Tekrar tekrar yazmamak için ortak bir metod yaptık
        private void OyunuBaslat(int basamak)
        {
            FrmOyun frm = new FrmOyun();
            frm.basamakSayisi = basamak;   // Kaç basamaklı olacağını diğer forma gönderiyoruz
            frm.aktifKullanici = kullaniciAdi; // Kullanıcı adını diğer forma gönderiyoruz
            frm.Show();
            this.Hide();
        }

        private void FrmSecim_Load(object sender, EventArgs e)
        {
            KenarlariYuvarlat(btn3Bas, 30);
            KenarlariYuvarlat(btn4Bas, 30);
            KenarlariYuvarlat(btn5Bas, 30);
        }

        private void btn3Bas_Click(object sender, EventArgs e)
        {
            OyunuBaslat(3);
        }

        private void btn4Bas_Click(object sender, EventArgs e)
        {
            OyunuBaslat(4);
        }

        private void btn5Bas_Click(object sender, EventArgs e)
        {
            OyunuBaslat(5);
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
