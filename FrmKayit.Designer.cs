namespace SayiTahminOyunu
{
    partial class FrmKayit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtKytAd = new TextBox();
            label2 = new Label();
            txtKytSifre = new TextBox();
            btnKaydet = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(69, 35);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 0;
            label1.Text = "User Name";
            // 
            // txtKytAd
            // 
            txtKytAd.Location = new Point(171, 35);
            txtKytAd.Name = "txtKytAd";
            txtKytAd.PlaceholderText = "Username";
            txtKytAd.Size = new Size(125, 27);
            txtKytAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(89, 70);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 2;
            label2.Text = "Password";
            // 
            // txtKytSifre
            // 
            txtKytSifre.Location = new Point(171, 70);
            txtKytSifre.Name = "txtKytSifre";
            txtKytSifre.PlaceholderText = "Password";
            txtKytSifre.Size = new Size(125, 27);
            txtKytSifre.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = SystemColors.InactiveCaption;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Location = new Point(182, 114);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveBorder;
            panel1.Controls.Add(txtKytAd);
            panel1.Controls.Add(btnKaydet);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtKytSifre);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(169, 113);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 167);
            panel1.TabIndex = 5;
            // 
            // FrmKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmKayit";
            Text = "FrmKayit";
            Load += FrmKayit_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtKytAd;
        private Label label2;
        private TextBox txtKytSifre;
        private Button btnKaydet;
        private Panel panel1;
    }
}