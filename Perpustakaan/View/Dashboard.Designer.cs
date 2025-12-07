namespace Perpustakaan.View
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.lbl_dashboard = new System.Windows.Forms.Label();
            this.btn_buku = new System.Windows.Forms.Button();
            this.btn_peminjaman = new System.Windows.Forms.Button();
            this.btn_pinjam = new System.Windows.Forms.Button();
            this.btn_logout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_dashboard
            // 
            this.lbl_dashboard.AutoSize = true;
            this.lbl_dashboard.Font = new System.Drawing.Font("Monotype Corsiva", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dashboard.ForeColor = System.Drawing.Color.LightSlateGray;
            this.lbl_dashboard.Location = new System.Drawing.Point(177, 46);
            this.lbl_dashboard.Name = "lbl_dashboard";
            this.lbl_dashboard.Size = new System.Drawing.Size(252, 36);
            this.lbl_dashboard.TabIndex = 2;
            this.lbl_dashboard.Text = "Welcome My Library";
            // 
            // btn_buku
            // 
            this.btn_buku.BackColor = System.Drawing.Color.LightSlateGray;
            this.btn_buku.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_buku.Location = new System.Drawing.Point(219, 143);
            this.btn_buku.Name = "btn_buku";
            this.btn_buku.Size = new System.Drawing.Size(180, 37);
            this.btn_buku.TabIndex = 3;
            this.btn_buku.Text = "Kelola Buku";
            this.btn_buku.UseVisualStyleBackColor = false;
            this.btn_buku.Click += new System.EventHandler(this.btn_buku_Click);
            // 
            // btn_peminjaman
            // 
            this.btn_peminjaman.BackColor = System.Drawing.Color.LightSlateGray;
            this.btn_peminjaman.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_peminjaman.Location = new System.Drawing.Point(219, 201);
            this.btn_peminjaman.Name = "btn_peminjaman";
            this.btn_peminjaman.Size = new System.Drawing.Size(180, 37);
            this.btn_peminjaman.TabIndex = 4;
            this.btn_peminjaman.Text = "Input Peminjaman";
            this.btn_peminjaman.UseVisualStyleBackColor = false;
            this.btn_peminjaman.Click += new System.EventHandler(this.btn_peminjaman_Click);
            // 
            // btn_pinjam
            // 
            this.btn_pinjam.BackColor = System.Drawing.Color.LightSlateGray;
            this.btn_pinjam.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_pinjam.Location = new System.Drawing.Point(219, 265);
            this.btn_pinjam.Name = "btn_pinjam";
            this.btn_pinjam.Size = new System.Drawing.Size(180, 37);
            this.btn_pinjam.TabIndex = 5;
            this.btn_pinjam.Text = "Daftar Peminjaman";
            this.btn_pinjam.UseVisualStyleBackColor = false;
            this.btn_pinjam.Click += new System.EventHandler(this.btn_pinjam_Click);
            // 
            // btn_logout
            // 
            this.btn_logout.Location = new System.Drawing.Point(95, 331);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(86, 35);
            this.btn_logout.TabIndex = 6;
            this.btn_logout.Text = "Log out";
            this.btn_logout.UseVisualStyleBackColor = true;
            this.btn_logout.Click += new System.EventHandler(this.btn_logout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(446, 123);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(203, 268);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.ClientSize = new System.Drawing.Size(650, 392);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_logout);
            this.Controls.Add(this.btn_pinjam);
            this.Controls.Add(this.btn_peminjaman);
            this.Controls.Add(this.btn_buku);
            this.Controls.Add(this.lbl_dashboard);
            this.Name = "Dashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_dashboard;
        private System.Windows.Forms.Button btn_buku;
        private System.Windows.Forms.Button btn_peminjaman;
        private System.Windows.Forms.Button btn_pinjam;
        private System.Windows.Forms.Button btn_logout;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}