namespace Perpustakaan.View
{
    partial class DataPeminjaman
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataPeminjaman));
            this.lbl_datapjm = new System.Windows.Forms.Label();
            this.dgv_peminjaman = new System.Windows.Forms.DataGridView();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_peminjaman)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_datapjm
            // 
            this.lbl_datapjm.AutoSize = true;
            this.lbl_datapjm.Font = new System.Drawing.Font("Monotype Corsiva", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_datapjm.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl_datapjm.Location = new System.Drawing.Point(284, 9);
            this.lbl_datapjm.Name = "lbl_datapjm";
            this.lbl_datapjm.Size = new System.Drawing.Size(197, 33);
            this.lbl_datapjm.TabIndex = 17;
            this.lbl_datapjm.Text = "Daftar Peminjam";
            // 
            // dgv_peminjaman
            // 
            this.dgv_peminjaman.BackgroundColor = System.Drawing.Color.PaleGoldenrod;
            this.dgv_peminjaman.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_peminjaman.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_peminjaman.Location = new System.Drawing.Point(118, 63);
            this.dgv_peminjaman.Name = "dgv_peminjaman";
            this.dgv_peminjaman.Size = new System.Drawing.Size(589, 287);
            this.dgv_peminjaman.TabIndex = 18;
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(188, 372);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(80, 35);
            this.btn_save.TabIndex = 19;
            this.btn_save.Text = "Add";
            this.btn_save.UseVisualStyleBackColor = true;
            // 
            // btn_back
            // 
            this.btn_back.Location = new System.Drawing.Point(547, 372);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(80, 35);
            this.btn_back.TabIndex = 31;
            this.btn_back.Text = "Back";
            this.btn_back.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 171);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 265);
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // DataPeminjaman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(788, 439);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.dgv_peminjaman);
            this.Controls.Add(this.lbl_datapjm);
            this.Name = "DataPeminjaman";
            this.Text = "DataPeminjaman";
            this.Load += new System.EventHandler(this.DataPeminjaman_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_peminjaman)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_datapjm;
        private System.Windows.Forms.DataGridView dgv_peminjaman;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}