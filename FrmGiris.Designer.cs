namespace SayiTahminOyunu
{
    partial class FrmGiris
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnKayitOl = new Button();
            btnGiris = new Button();
            txtSifre = new TextBox();
            label2 = new Label();
            txtAd = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            label3 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = SystemColors.InactiveCaption;
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Location = new Point(99, 319);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(94, 29);
            btnKayitOl.TabIndex = 11;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = SystemColors.InactiveCaption;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Location = new Point(99, 179);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(94, 29);
            btnGiris.TabIndex = 10;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // txtSifre
            // 
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Location = new Point(83, 139);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.PlaceholderText = "Password";
            txtSifre.Size = new Size(125, 20);
            txtSifre.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(107, 116);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 8;
            label2.Text = "Password";
            // 
            // txtAd
            // 
            txtAd.BorderStyle = BorderStyle.None;
            txtAd.Location = new Point(83, 93);
            txtAd.Name = "txtAd";
            txtAd.PlaceholderText = "Username";
            txtAd.Size = new Size(125, 20);
            txtAd.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(105, 61);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 6;
            label1.Text = "User Name";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveBorder;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAd);
            panel1.Controls.Add(btnKayitOl);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnGiris);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSifre);
            panel1.Location = new Point(233, 39);
            panel1.Name = "panel1";
            panel1.Size = new Size(315, 370);
            panel1.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 285);
            label3.Name = "label3";
            label3.Size = new Size(133, 20);
            label3.TabIndex = 12;
            label3.Text = "Hesabınız yok mu?";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 150;
            timer1.Tick += timer1_Tick;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmGiris";
            Text = "Form1";
            Load += FrmGiris_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnKayitOl;
        private Button btnGiris;
        private TextBox txtSifre;
        private Label label2;
        private TextBox txtAd;
        private Label label1;
        private Panel panel1;
        private Label label3;
        private System.Windows.Forms.Timer timer1;
    }
}
