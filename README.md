# 🎲 Sayı Tahmin Oyunu (Number Guessing Game)

C# Windows Forms ve SQL Server kullanılarak geliştirilmiş, görsel arayüzü ve veritabanı bağlantısı olan kapsamlı bir Sayı Tahmin Oyunu. Kullanıcılar kayıt olup giriş yapabilir, farklı zorluk seviyelerinde yarışabilir ve liderlik tablosunda yerini alabilir.



<img width="337" height="209" alt="Ekran görüntüsü 2025-12-31 231741" src="https://github.com/user-attachments/assets/bc9a538e-4fc2-4320-948d-ca46757fa579" />
<img width="795" height="483" alt="Ekran görüntüsü 2025-12-31 231731" src="https://github.com/user-attachments/assets/3073d9f4-4e32-46ee-8343-0955529cce1a" />
<img width="792" height="480" alt="Ekran görüntüsü 2025-12-31 231640" src="https://github.com/user-attachments/assets/21449e50-27d9-4056-b563-08801542c6c1" />
<img width="796" height="475" alt="Ekran görüntüsü 2025-12-31 231600" src="https://github.com/user-attachments/assets/b87378e5-35e9-432b-90ba-caa7491623b6" />
<img width="798" height="480" alt="Ekran görüntüsü 2025-12-31 231454" src="https://github.com/user-attachments/assets/7a08f750-6e14-4aea-a9c1-d275440c5e90" />
<img width="795" height="477" alt="Ekran görüntüsü 2025-12-31 231439" src="https://github.com/user-attachments/assets/8cd29413-a6d0-479a-bfa4-144c1a635ccf" />
<img width="797" height="480" alt="Ekran görüntüsü 2025-12-31 231402" src="https://github.com/user-attachments/assets/a8bb4250-4eeb-4d31-9789-39e1030889ed" />
<img width="793" height="482" alt="Ekran görüntüsü 2025-12-31 231349" src="https://github.com/user-attachments/assets/4f653464-3bf3-48d8-8d22-56684bb179e5" />


## 🌟 Özellikler

* **🔒 Kullanıcı Sistemi:** Güvenli kayıt ol ve giriş yap ekranları.
* **📊 Veritabanı Entegrasyonu:** Kullanıcı bilgileri ve oyun skorları SQL Server'da saklanır.
* **🎚️ Zorluk Seviyeleri:**
    * 🟢 **Easy (Kolay):** 3 Basamaklı
    * 🟡 **Medium (Orta):** 4 Basamaklı
    * 🔴 **Hard (Zor):** 5 Basamaklı
* **🎨 Renkli İpucu Sistemi:** Wordle benzeri mantık ile kullanıcıyı yönlendirir.
* **🏆 Liderlik Tablosu:** Sağ altta kayan yazı animasyonu ile desteklenmiş canlı skor tablosu.
* **✨ Modern Arayüz:**
    * Yuvarlatılmış köşeler (Border Radius)
    * Şeffaf (Transparent) arka planlar
    * Kayan yazı efektleri (Marquee)
    * Özel silme (Delete) tuşu

## 🎮 Nasıl Oynanır? (Renklerin Anlamı)

Oyun rastgele bir sayı tutar (Rakamlar tekrar edebilir, örn: 122). Tahmin yaptığınızda kutucuklar şu renklere boyanır:

* **🟩 YEŞİL:** Rakam var ve yeri doğru.
* **🟧 TURUNCU:** Rakam var ama yeri yanlış.
* **🟥 KIRMIZI:** Bu rakam tutulan sayıda hiç yok.
* **🟦 MAVİ:** Daha önce olmayan (Kırmızı çıkan) bir rakamı tekrar kullanırsanız uyarı olarak mavi yanar.

## 🛠️ Kurulum

Projeyi kendi bilgisayarınızda çalıştırmak için:

### 1. Veritabanını Oluşturun
SQL Server Management Studio'yu açın ve aşağıdaki kodları çalıştırarak veritabanını hazırlayın:

<img width="568" height="264" alt="Ekran görüntüsü 2025-12-31 231858" src="https://github.com/user-attachments/assets/9bbce861-c00a-4e88-8003-c59f4f52442f" />
<img width="347" height="180" alt="Ekran görüntüsü 2025-12-31 231852" src="https://github.com/user-attachments/assets/39d0f152-4b32-4595-95c9-1065127ff4d5" />

```sql
CREATE DATABASE SayiTahminDB;
GO
USE SayiTahminDB;
GO

-- Kullanıcılar Tablosu
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    Password NVARCHAR(50)
);

-- Skorlar Tablosu
CREATE TABLE Scores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50),
    Score INT,
    Difficulty INT,
    GameDate DATETIME DEFAULT GETDATE()
);

Tamamdır kuzen, senin için o README dosyasını en baştan, eksiksiz ve tertemiz bir şekilde tekrar hazırladım.

Bunu direkt kopyalayıp GitHub'daki README.md dosyanın içine yapıştırabilirsin.

Markdown

# 🎲 Sayı Tahmin Oyunu (Number Guessing Game)

C# Windows Forms ve SQL Server kullanılarak geliştirilmiş, görsel arayüzü ve veritabanı bağlantısı olan kapsamlı bir Sayı Tahmin Oyunu. Kullanıcılar kayıt olup giriş yapabilir, farklı zorluk seviyelerinde yarışabilir ve liderlik tablosunda yerini alabilir.

![Proje Görseli](https://via.placeholder.com/800x400?text=Oyun+Ekran+Goruntusu+Buraya)
*(Buraya oyunun ekran görüntüsünü ekleyebilirsiniz)*

## 🌟 Özellikler

* **🔒 Kullanıcı Sistemi:** Güvenli kayıt ol ve giriş yap ekranları.
* **📊 Veritabanı Entegrasyonu:** Kullanıcı bilgileri ve oyun skorları SQL Server'da saklanır.
* **🎚️ Zorluk Seviyeleri:**
    * 🟢 **Easy (Kolay):** 3 Basamaklı
    * 🟡 **Medium (Orta):** 4 Basamaklı
    * 🔴 **Hard (Zor):** 5 Basamaklı
* **🎨 Renkli İpucu Sistemi:** Wordle benzeri mantık ile kullanıcıyı yönlendirir.
* **🏆 Liderlik Tablosu:** Sağ altta kayan yazı animasyonu ile desteklenmiş canlı skor tablosu.
* **✨ Modern Arayüz:**
    * Yuvarlatılmış köşeler (Border Radius)
    * Şeffaf (Transparent) arka planlar
    * Kayan yazı efektleri (Marquee)
    * Özel silme (Delete) tuşu

## 🎮 Nasıl Oynanır? (Renklerin Anlamı)

Oyun rastgele bir sayı tutar (Rakamlar tekrar edebilir, örn: 122). Tahmin yaptığınızda kutucuklar şu renklere boyanır:

* **🟩 YEŞİL:** Rakam var ve yeri doğru.
* **🟧 TURUNCU:** Rakam var ama yeri yanlış.
* **🟥 KIRMIZI:** Bu rakam tutulan sayıda hiç yok.
* **🟦 MAVİ:** Daha önce olmayan (Kırmızı çıkan) bir rakamı tekrar kullanırsanız uyarı olarak mavi yanar.

## 🛠️ Kurulum

Projeyi kendi bilgisayarınızda çalıştırmak için:

### 1. Veritabanını Oluşturun
SQL Server Management Studio'yu açın ve aşağıdaki kodları çalıştırarak veritabanını hazırlayın:

```sql
CREATE DATABASE SayiTahminDB;
GO
USE SayiTahminDB;
GO

-- Kullanıcılar Tablosu
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    Password NVARCHAR(50)
);

-- Skorlar Tablosu
CREATE TABLE Scores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50),
    Score INT,
    Difficulty INT,
    GameDate DATETIME DEFAULT GETDATE()
);
2. Bağlantı Adresini Güncelleyin
Proje içerisindeki SqlConnection satırını kendi SQL sunucunuza göre düzenleyin:

SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=SayiTahminDB;Integrated Security=True");

💻 Kullanılan Teknolojiler
Programlama Dili: C#

Arayüz: Windows Forms (WinForms) / .NET Framework

Veritabanı: MSSQL (ADO.NET)

Araçlar: Visual Studio, SQL Server Management Studio
