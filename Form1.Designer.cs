namespace YilanOyunu
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.skorTablosu = new System.Windows.Forms.ListView();
            this.restart_btn = new System.Windows.Forms.Button();
            this.skor_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(26, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(650, 650);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(703, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "PUAN";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(731, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "0";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.label3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(848, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 29);
            this.label3.TabIndex = 3;
            this.label3.Text = "BAŞLA";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(682, 536);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 58);
            this.label4.TabIndex = 4;
            this.label4.Text = " ";
            this.label4.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // skorTablosu
            // 
            this.skorTablosu.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.skorTablosu.HideSelection = false;
            this.skorTablosu.Location = new System.Drawing.Point(1010, 17);
            this.skorTablosu.Name = "skorTablosu";
            this.skorTablosu.Size = new System.Drawing.Size(314, 480);
            this.skorTablosu.TabIndex = 5;
            this.skorTablosu.UseCompatibleStateImageBehavior = false;
            this.skorTablosu.Visible = false;
            this.skorTablosu.SelectedIndexChanged += new System.EventHandler(this.SkorTablosu_SelectedIndexChanged);
            // 
            // restart_btn
            // 
            this.restart_btn.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.restart_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.restart_btn.Location = new System.Drawing.Point(714, 106);
            this.restart_btn.Name = "restart_btn";
            this.restart_btn.Size = new System.Drawing.Size(213, 37);
            this.restart_btn.TabIndex = 6;
            this.restart_btn.Text = "YENİDEN OYNA";
            this.restart_btn.UseVisualStyleBackColor = false;
            this.restart_btn.Visible = false;
            this.restart_btn.Click += new System.EventHandler(this.restart_btn_Click);
            // 
            // skor_btn
            // 
            this.skor_btn.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.skor_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.skor_btn.Location = new System.Drawing.Point(714, 168);
            this.skor_btn.Name = "skor_btn";
            this.skor_btn.Size = new System.Drawing.Size(207, 38);
            this.skor_btn.TabIndex = 7;
            this.skor_btn.Text = "SKORLAR TABLOSU";
            this.skor_btn.UseVisualStyleBackColor = false;
            this.skor_btn.Click += new System.EventHandler(this.skor_btn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1333, 724);
            this.Controls.Add(this.skor_btn);
            this.Controls.Add(this.restart_btn);
            this.Controls.Add(this.skorTablosu);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ListView skorTablosu;
        private System.Windows.Forms.Button restart_btn;
        private System.Windows.Forms.Button skor_btn;
    }
}

