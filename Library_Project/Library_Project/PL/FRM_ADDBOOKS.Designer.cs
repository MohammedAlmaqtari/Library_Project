namespace Library_Project.PL
{
    partial class FRM_ADDBOOKS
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_ADDBOOKS));
            this.btnAddBook = new Bunifu.Framework.UI.BunifuThinButton2();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtBookLanguage = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.CB_BooksCAT = new System.Windows.Forms.ComboBox();
            this.txtBookPrice = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAuthorName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBookName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label7 = new System.Windows.Forms.Label();
            this.lb_Title = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuBtnExit = new Bunifu.Framework.UI.BunifuImageButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddBook
            // 
            this.btnAddBook.ActiveBorderThickness = 1;
            this.btnAddBook.ActiveCornerRadius = 20;
            this.btnAddBook.ActiveFillColor = System.Drawing.Color.Maroon;
            this.btnAddBook.ActiveForecolor = System.Drawing.Color.White;
            this.btnAddBook.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAddBook.BackColor = System.Drawing.Color.White;
            this.btnAddBook.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBook.BackgroundImage")));
            this.btnAddBook.ButtonText = "اضافة";
            this.btnAddBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook.IdleBorderThickness = 1;
            this.btnAddBook.IdleCornerRadius = 18;
            this.btnAddBook.IdleFillColor = System.Drawing.Color.White;
            this.btnAddBook.IdleForecolor = System.Drawing.Color.SeaGreen;
            this.btnAddBook.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook.Location = new System.Drawing.Point(120, 584);
            this.btnAddBook.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(346, 62);
            this.btnAddBook.TabIndex = 5;
            this.btnAddBook.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtBookLanguage);
            this.groupBox1.Controls.Add(this.linkLabel1);
            this.groupBox1.Controls.Add(this.CB_BooksCAT);
            this.groupBox1.Controls.Add(this.txtBookPrice);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtAuthorName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtBookName);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.lb_Title);
            this.groupBox1.Location = new System.Drawing.Point(56, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(481, 558);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "معلومات الكتاب";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtBookLanguage
            // 
            this.txtBookLanguage.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtBookLanguage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBookLanguage.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtBookLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBookLanguage.HintForeColor = System.Drawing.Color.Empty;
            this.txtBookLanguage.HintText = "";
            this.txtBookLanguage.isPassword = false;
            this.txtBookLanguage.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtBookLanguage.LineIdleColor = System.Drawing.Color.Gray;
            this.txtBookLanguage.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtBookLanguage.LineThickness = 5;
            this.txtBookLanguage.Location = new System.Drawing.Point(8, 494);
            this.txtBookLanguage.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtBookLanguage.Name = "txtBookLanguage";
            this.txtBookLanguage.Size = new System.Drawing.Size(457, 44);
            this.txtBookLanguage.TabIndex = 12;
            this.txtBookLanguage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(323, 300);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(152, 27);
            this.linkLabel1.TabIndex = 11;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "اضافة صنف جديد";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // CB_BooksCAT
            // 
            this.CB_BooksCAT.FormattingEnabled = true;
            this.CB_BooksCAT.Location = new System.Drawing.Point(9, 297);
            this.CB_BooksCAT.Name = "CB_BooksCAT";
            this.CB_BooksCAT.Size = new System.Drawing.Size(307, 34);
            this.CB_BooksCAT.TabIndex = 9;
            // 
            // txtBookPrice
            // 
            this.txtBookPrice.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtBookPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBookPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtBookPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBookPrice.HintForeColor = System.Drawing.Color.Empty;
            this.txtBookPrice.HintText = "";
            this.txtBookPrice.isPassword = false;
            this.txtBookPrice.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtBookPrice.LineIdleColor = System.Drawing.Color.Gray;
            this.txtBookPrice.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtBookPrice.LineThickness = 5;
            this.txtBookPrice.Location = new System.Drawing.Point(8, 388);
            this.txtBookPrice.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtBookPrice.Name = "txtBookPrice";
            this.txtBookPrice.Size = new System.Drawing.Size(463, 44);
            this.txtBookPrice.TabIndex = 8;
            this.txtBookPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(359, 353);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "سعر الكتاب";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(349, 249);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 29);
            this.label2.TabIndex = 7;
            this.label2.Text = "صنف الكتاب";
            // 
            // txtAuthorName
            // 
            this.txtAuthorName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtAuthorName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAuthorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAuthorName.HintForeColor = System.Drawing.Color.Empty;
            this.txtAuthorName.HintText = "";
            this.txtAuthorName.isPassword = false;
            this.txtAuthorName.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtAuthorName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtAuthorName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtAuthorName.LineThickness = 5;
            this.txtAuthorName.Location = new System.Drawing.Point(8, 189);
            this.txtAuthorName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtAuthorName.Name = "txtAuthorName";
            this.txtAuthorName.Size = new System.Drawing.Size(457, 44);
            this.txtAuthorName.TabIndex = 6;
            this.txtAuthorName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(357, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 29);
            this.label1.TabIndex = 5;
            this.label1.Text = "اسم المؤلف";
            // 
            // txtBookName
            // 
            this.txtBookName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtBookName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBookName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBookName.HintForeColor = System.Drawing.Color.Empty;
            this.txtBookName.HintText = "";
            this.txtBookName.isPassword = false;
            this.txtBookName.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtBookName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtBookName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtBookName.LineThickness = 5;
            this.txtBookName.Location = new System.Drawing.Point(8, 87);
            this.txtBookName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.Size = new System.Drawing.Size(463, 44);
            this.txtBookName.TabIndex = 4;
            this.txtBookName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(368, 459);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 29);
            this.label7.TabIndex = 3;
            this.label7.Text = "لغة الكتاب";
            // 
            // lb_Title
            // 
            this.lb_Title.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lb_Title.AutoSize = true;
            this.lb_Title.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Title.Location = new System.Drawing.Point(378, 52);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(98, 29);
            this.lb_Title.TabIndex = 3;
            this.lb_Title.Text = "اسم الكتاب";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 20;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuBtnExit
            // 
            this.bunifuBtnExit.BackColor = System.Drawing.Color.Transparent;
            this.bunifuBtnExit.Image = global::Library_Project.Properties.Resources.delete_sign_64px;
            this.bunifuBtnExit.ImageActive = null;
            this.bunifuBtnExit.Location = new System.Drawing.Point(12, 12);
            this.bunifuBtnExit.Name = "bunifuBtnExit";
            this.bunifuBtnExit.Size = new System.Drawing.Size(38, 43);
            this.bunifuBtnExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuBtnExit.TabIndex = 7;
            this.bunifuBtnExit.TabStop = false;
            this.bunifuBtnExit.Zoom = 10;
            this.bunifuBtnExit.Click += new System.EventHandler(this.bunifuBtnExit_Click);
            // 
            // FRM_ADDBOOKS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(553, 663);
            this.Controls.Add(this.bunifuBtnExit);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAddBook);
            this.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FRM_ADDBOOKS";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_ADDBOOKS";
            this.Load += new System.EventHandler(this.FRM_ADDBOOKS_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public Bunifu.Framework.UI.BunifuThinButton2 btnAddBook;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lb_Title;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtBookPrice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtBookName;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtAuthorName;
        private System.Windows.Forms.Label label7;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuImageButton bunifuBtnExit;
        private System.Windows.Forms.LinkLabel linkLabel1;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtBookLanguage;
        public System.Windows.Forms.ComboBox CB_BooksCAT;
    }
}