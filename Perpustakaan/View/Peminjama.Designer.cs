namespace Perpustakaan.View
{
    partial class Peminjama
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
            this.lbl_databuku = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_namap = new System.Windows.Forms.TextBox();
            this.btn_back = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_buku = new System.Windows.Forms.TextBox();
            this.dtp_pinjam = new System.Windows.Forms.DateTimePicker();
            this.dtp_kembali = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lbl_databuku
            // 
            this.lbl_databuku.AutoSize = true;
            this.lbl_databuku.Font = new System.Drawing.Font("Monotype Corsiva", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_databuku.Location = new System.Drawing.Point(226, 28);
            this.lbl_databuku.Name = "lbl_databuku";
            this.lbl_databuku.Size = new System.Drawing.Size(205, 33);
            this.lbl_databuku.TabIndex = 16;
            this.lbl_databuku.Text = "Peminjaman Buku";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(128, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 17;
            this.label1.Text = "Nama Peminjam";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_namap
            // 
            this.txt_namap.Location = new System.Drawing.Point(308, 120);
            this.txt_namap.Name = "txt_namap";
            this.txt_namap.Size = new System.Drawing.Size(192, 20);
            this.txt_namap.TabIndex = 18;
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(39, 298);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(80, 35);
            this.btn_back.TabIndex = 30;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(128, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 22);
            this.label2.TabIndex = 20;
            this.label2.Text = "Tanggal pinjam";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(128, 235);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 22);
            this.label3.TabIndex = 22;
            this.label3.Text = "Tanggal kembali";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Sylfaen", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(128, 161);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 22);
            this.label5.TabIndex = 26;
            this.label5.Text = "Judul buku";
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(525, 298);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(80, 35);
            this.btn_save.TabIndex = 29;
            this.btn_save.Text = "save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_buku
            // 
            this.txt_buku.Location = new System.Drawing.Point(308, 164);
            this.txt_buku.Name = "txt_buku";
            this.txt_buku.Size = new System.Drawing.Size(192, 20);
            this.txt_buku.TabIndex = 31;
            // 
            // dtp_pinjam
            // 
            this.dtp_pinjam.Location = new System.Drawing.Point(308, 198);
            this.dtp_pinjam.Name = "dtp_pinjam";
            this.dtp_pinjam.Size = new System.Drawing.Size(200, 20);
            this.dtp_pinjam.TabIndex = 32;
            // 
            // dtp_kembali
            // 
            this.dtp_kembali.Location = new System.Drawing.Point(308, 237);
            this.dtp_kembali.Name = "dtp_kembali";
            this.dtp_kembali.Size = new System.Drawing.Size(200, 20);
            this.dtp_kembali.TabIndex = 33;
            // 
            // Peminjama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.ClientSize = new System.Drawing.Size(676, 369);
            this.Controls.Add(this.dtp_kembali);
            this.Controls.Add(this.dtp_pinjam);
            this.Controls.Add(this.txt_buku);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_namap);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_databuku);
            this.Name = "Peminjama";
            this.Text = "Peminjaman";
            this.Load += new System.EventHandler(this.Peminjama_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_databuku;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_namap;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.TextBox txt_buku;
        private System.Windows.Forms.DateTimePicker dtp_pinjam;
        private System.Windows.Forms.DateTimePicker dtp_kembali;
    }
}