namespace SayiTahminOyunu
{
    partial class FrmOyun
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
            txtTahmin = new TextBox();
            btnTahminEt = new Button();
            lblPuan = new Label();
            dataGridSkor = new DataGridView();
            flowSonuc = new FlowLayoutPanel();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn0 = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridSkor).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtTahmin
            // 
            txtTahmin.Location = new Point(10, 56);
            txtTahmin.Name = "txtTahmin";
            txtTahmin.Size = new Size(323, 27);
            txtTahmin.TabIndex = 0;
            // 
            // btnTahminEt
            // 
            btnTahminEt.Location = new Point(10, 118);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(323, 42);
            btnTahminEt.TabIndex = 1;
            btnTahminEt.Text = "Tahmin Et";
            btnTahminEt.UseVisualStyleBackColor = true;
            btnTahminEt.Click += btnTahminEt_Click;
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPuan.Location = new Point(254, 21);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(79, 20);
            lblPuan.TabIndex = 2;
            lblPuan.Text = "Puan: 100";
            // 
            // dataGridSkor
            // 
            dataGridSkor.BackgroundColor = SystemColors.InactiveBorder;
            dataGridSkor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridSkor.GridColor = SystemColors.InactiveBorder;
            dataGridSkor.Location = new Point(467, 263);
            dataGridSkor.Name = "dataGridSkor";
            dataGridSkor.RowHeadersWidth = 51;
            dataGridSkor.Size = new Size(321, 175);
            dataGridSkor.TabIndex = 3;
            // 
            // flowSonuc
            // 
            flowSonuc.AutoScroll = true;
            flowSonuc.BackColor = SystemColors.InactiveBorder;
            flowSonuc.Location = new Point(467, 12);
            flowSonuc.Name = "flowSonuc";
            flowSonuc.Size = new Size(321, 225);
            flowSonuc.TabIndex = 4;
            // 
            // btn1
            // 
            btn1.Location = new Point(18, 24);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 5;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Tus_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(112, 24);
            btn2.Name = "btn2";
            btn2.Size = new Size(94, 29);
            btn2.TabIndex = 6;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Tus_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(212, 24);
            btn3.Name = "btn3";
            btn3.Size = new Size(94, 29);
            btn3.TabIndex = 7;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Tus_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(18, 59);
            btn4.Name = "btn4";
            btn4.Size = new Size(94, 29);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Tus_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(112, 59);
            btn5.Name = "btn5";
            btn5.Size = new Size(94, 29);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Tus_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(212, 59);
            btn6.Name = "btn6";
            btn6.Size = new Size(94, 29);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Tus_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(18, 94);
            btn7.Name = "btn7";
            btn7.Size = new Size(94, 29);
            btn7.TabIndex = 11;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Tus_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(112, 94);
            btn8.Name = "btn8";
            btn8.Size = new Size(94, 29);
            btn8.TabIndex = 12;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Tus_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(212, 94);
            btn9.Name = "btn9";
            btn9.Size = new Size(94, 29);
            btn9.TabIndex = 13;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Tus_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(112, 129);
            btn0.Name = "btn0";
            btn0.Size = new Size(94, 29);
            btn0.TabIndex = 14;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Tus_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveBorder;
            panel1.Controls.Add(btn2);
            panel1.Controls.Add(btn0);
            panel1.Controls.Add(btn1);
            panel1.Controls.Add(btn9);
            panel1.Controls.Add(btn3);
            panel1.Controls.Add(btn8);
            panel1.Controls.Add(btn4);
            panel1.Controls.Add(btn7);
            panel1.Controls.Add(btn5);
            panel1.Controls.Add(btn6);
            panel1.Location = new Point(12, 263);
            panel1.Name = "panel1";
            panel1.Size = new Size(341, 175);
            panel1.TabIndex = 15;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveBorder;
            panel2.Controls.Add(txtTahmin);
            panel2.Controls.Add(btnTahminEt);
            panel2.Controls.Add(lblPuan);
            panel2.Location = new Point(12, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(341, 175);
            panel2.TabIndex = 16;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(467, 240);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 17;
            label1.Text = "Leaderboard";
            // 
            // FrmOyun
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(flowSonuc);
            Controls.Add(dataGridSkor);
            Name = "FrmOyun";
            Text = "FrmOyun";
            Load += FrmOyun_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridSkor).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTahmin;
        private Button btnTahminEt;
        private Label lblPuan;
        private DataGridView dataGridSkor;
        private FlowLayoutPanel flowSonuc;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn0;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
    }
}