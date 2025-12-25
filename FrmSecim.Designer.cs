namespace SayiTahminOyunu
{
    partial class FrmSecim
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
            btn3Bas = new Button();
            btn4Bas = new Button();
            btn5Bas = new Button();
            SuspendLayout();
            // 
            // btn3Bas
            // 
            btn3Bas.BackColor = SystemColors.Window;
            btn3Bas.FlatAppearance.BorderSize = 0;
            btn3Bas.FlatStyle = FlatStyle.Flat;
            btn3Bas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn3Bas.Location = new Point(12, 12);
            btn3Bas.Name = "btn3Bas";
            btn3Bas.Size = new Size(249, 426);
            btn3Bas.TabIndex = 0;
            btn3Bas.Text = "3 Digits";
            btn3Bas.UseVisualStyleBackColor = false;
            btn3Bas.Click += btn3Bas_Click;
            // 
            // btn4Bas
            // 
            btn4Bas.BackColor = SystemColors.Window;
            btn4Bas.FlatAppearance.BorderSize = 0;
            btn4Bas.FlatStyle = FlatStyle.Flat;
            btn4Bas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn4Bas.Location = new Point(267, 12);
            btn4Bas.Name = "btn4Bas";
            btn4Bas.Size = new Size(265, 426);
            btn4Bas.TabIndex = 1;
            btn4Bas.Text = "4 Digits";
            btn4Bas.UseVisualStyleBackColor = false;
            btn4Bas.Click += btn4Bas_Click;
            // 
            // btn5Bas
            // 
            btn5Bas.BackColor = SystemColors.Window;
            btn5Bas.FlatAppearance.BorderSize = 0;
            btn5Bas.FlatStyle = FlatStyle.Flat;
            btn5Bas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn5Bas.Location = new Point(538, 12);
            btn5Bas.Name = "btn5Bas";
            btn5Bas.Size = new Size(250, 426);
            btn5Bas.TabIndex = 2;
            btn5Bas.Text = "5 Digits";
            btn5Bas.UseVisualStyleBackColor = false;
            btn5Bas.Click += btn5Bas_Click;
            // 
            // FrmSecim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn5Bas);
            Controls.Add(btn4Bas);
            Controls.Add(btn3Bas);
            Name = "FrmSecim";
            Text = "FrmSecim";
            Load += FrmSecim_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btn3Bas;
        private Button btn4Bas;
        private Button btn5Bas;
    }
}