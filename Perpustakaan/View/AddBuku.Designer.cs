namespace Perpustakaan.View
{
    partial class AddBuku
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lbl_databuku = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.pictureBox_buku = new System.Windows.Forms.PictureBox();
            this.txt_categori = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_penulis = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_stok = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_judul = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_upload = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_buku)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_databuku
            // 
            this.lbl_databuku.AutoSize = true;
            this.lbl_databuku.BackColor = System.Drawing.Color.LightSlateGray;
            this.lbl_databuku.Font = new System.Drawing.Font("Monotype Corsiva", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_databuku.ForeColor = System.Drawing.Color.PaleGoldenrod;
            this.lbl_databuku.Location = new System.Drawing.Point(231, 25);
            this.lbl_databuku.Name = "lbl_databuku";
            this.lbl_databuku.Size = new System.Drawing.Size(129, 36);
            this.lbl_databuku.TabIndex = 1;
            this.lbl_databuku.Text = "Add Buku";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSlateGray;
            this.label1.Font = new System.Drawing.Font("Sylfaen", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.LemonChiffon;
            this.label1.Location = new System.Drawing.Point(211, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "Id buku";
            // 
            // txt_id
            // 
            this.txt_id.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txt_id.Location = new System.Drawing.Point(326, 97);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(192, 20);
            this.txt_id.TabIndex = 3;
            // 
            // pictureBox_buku
            // 
            this.pictureBox_buku.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pictureBox_buku.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_buku.Location = new System.Drawing.Point(59, 94);
            this.pictureBox_buku.Name = "pictureBox_buku";
            this.pictureBox_buku.Size = new System.Drawing.Size(116, 146);
            this.pictureBox_buku.TabIndex = 4;
            this.pictureBox_buku.TabStop = false;
            // 
            // txt_categori
            // 
            this.txt_categori.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txt_categori.Location = new System.Drawing.Point(326, 230);
            this.txt_categori.Name = "txt_categori";
            this.txt_categori.Size = new System.Drawing.Size(192, 20);
            this.txt_categori.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightSlateGray;
            this.label2.Font = new System.Drawing.Font("Sylfaen", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.LemonChiffon;
            this.label2.Location = new System.Drawing.Point(211, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "Penulis";
            // 
            // txt_penulis
            // 
            this.txt_penulis.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txt_penulis.Location = new System.Drawing.Point(326, 185);
            this.txt_penulis.Name = "txt_penulis";
            this.txt_penulis.Size = new System.Drawing.Size(192, 20);
            this.txt_penulis.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightSlateGray;
            this.label3.Font = new System.Drawing.Font("Sylfaen", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.LemonChiffon;
            this.label3.Location = new System.Drawing.Point(211, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 22);
            this.label3.TabIndex = 7;
            this.label3.Text = "Category";
            // 
            // txt_stok
            // 
            this.txt_stok.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txt_stok.Location = new System.Drawing.Point(326, 270);
            this.txt_stok.Name = "txt_stok";
            this.txt_stok.Size = new System.Drawing.Size(192, 20);
            this.txt_stok.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightSlateGray;
            this.label4.Font = new System.Drawing.Font("Sylfaen", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.LemonChiffon;
            this.label4.Location = new System.Drawing.Point(211, 267);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 22);
            this.label4.TabIndex = 9;
            this.label4.Text = "Stok";
            // 
            // txt_judul
            // 
            this.txt_judul.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txt_judul.Location = new System.Drawing.Point(326, 144);
            this.txt_judul.Name = "txt_judul";
            this.txt_judul.Size = new System.Drawing.Size(192, 20);
            this.txt_judul.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.LightSlateGray;
            this.label5.Font = new System.Drawing.Font("Sylfaen", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.LemonChiffon;
            this.label5.Location = new System.Drawing.Point(211, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 22);
            this.label5.TabIndex = 11;
            this.label5.Text = "Judul buku";
            // 
            // btn_upload
            // 
            this.btn_upload.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.btn_upload.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_upload.Location = new System.Drawing.Point(59, 246);
            this.btn_upload.Name = "btn_upload";
            this.btn_upload.Size = new System.Drawing.Size(116, 23);
            this.btn_upload.TabIndex = 13;
            this.btn_upload.Text = "Upload";
            this.btn_upload.UseVisualStyleBackColor = false;
            this.btn_upload.Click += new System.EventHandler(this.btn_upload_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.btn_save.Location = new System.Drawing.Point(530, 316);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(80, 35);
            this.btn_save.TabIndex = 14;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.btn_back.Location = new System.Drawing.Point(30, 316);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(80, 35);
            this.btn_back.TabIndex = 15;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // AddBuku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(622, 363);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_upload);
            this.Controls.Add(this.txt_judul);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_stok);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_penulis);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_categori);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox_buku);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_databuku);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "AddBuku";
            this.Text = "AddBuku";
            this.Load += new System.EventHandler(this.AddBuku_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_buku)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_databuku;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.PictureBox pictureBox_buku;
        private System.Windows.Forms.TextBox txt_categori;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_penulis;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_stok;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_judul;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_upload;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_back;
    }
}
