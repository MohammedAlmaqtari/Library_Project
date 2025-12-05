namespace Library_Project.PL
{
    partial class FRM_ADDCAT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_ADDCAT));
            this.lb_Title = new System.Windows.Forms.Label();
            this.txtCATName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.btnAddCAT = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuBtnExit = new Bunifu.Framework.UI.BunifuImageButton();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lb_Title.AutoSize = true;
            this.lb_Title.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Title.Location = new System.Drawing.Point(176, 148);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(253, 70);
            this.lb_Title.TabIndex = 2;
            this.lb_Title.Text = "اسم الصنف";
            // 
            // txtCATName
            // 
            this.txtCATName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtCATName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCATName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txtCATName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCATName.HintForeColor = System.Drawing.Color.Empty;
            this.txtCATName.HintText = "اسم الصنف";
            this.txtCATName.isPassword = false;
            this.txtCATName.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtCATName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtCATName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtCATName.LineThickness = 6;
            this.txtCATName.Location = new System.Drawing.Point(50, 246);
            this.txtCATName.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.txtCATName.Name = "txtCATName";
            this.txtCATName.Size = new System.Drawing.Size(520, 57);
            this.txtCATName.TabIndex = 3;
            this.txtCATName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 15;
            this.bunifuElipse1.TargetControl = this;
            // 
            // btnAddCAT
            // 
            this.btnAddCAT.ActiveBorderThickness = 1;
            this.btnAddCAT.ActiveCornerRadius = 20;
            this.btnAddCAT.ActiveFillColor = System.Drawing.Color.Maroon;
            this.btnAddCAT.ActiveForecolor = System.Drawing.Color.White;
            this.btnAddCAT.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddCAT.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAddCAT.BackColor = System.Drawing.Color.White;
            this.btnAddCAT.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddCAT.BackgroundImage")));
            this.btnAddCAT.ButtonText = "اضافة";
            this.btnAddCAT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCAT.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCAT.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnAddCAT.IdleBorderThickness = 1;
            this.btnAddCAT.IdleCornerRadius = 18;
            this.btnAddCAT.IdleFillColor = System.Drawing.Color.White;
            this.btnAddCAT.IdleForecolor = System.Drawing.Color.SeaGreen;
            this.btnAddCAT.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddCAT.Location = new System.Drawing.Point(141, 431);
            this.btnAddCAT.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnAddCAT.Name = "btnAddCAT";
            this.btnAddCAT.Size = new System.Drawing.Size(318, 62);
            this.btnAddCAT.TabIndex = 4;
            this.btnAddCAT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddCAT.Click += new System.EventHandler(this.btnAddCAT_Click);
            // 
            // bunifuBtnExit
            // 
            this.bunifuBtnExit.BackColor = System.Drawing.Color.Transparent;
            this.bunifuBtnExit.Image = global::Library_Project.Properties.Resources.delete_sign_64px;
            this.bunifuBtnExit.ImageActive = null;
            this.bunifuBtnExit.Location = new System.Drawing.Point(2, 2);
            this.bunifuBtnExit.Name = "bunifuBtnExit";
            this.bunifuBtnExit.Size = new System.Drawing.Size(38, 43);
            this.bunifuBtnExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuBtnExit.TabIndex = 1;
            this.bunifuBtnExit.TabStop = false;
            this.bunifuBtnExit.Zoom = 10;
            // 
            // FRM_ADDCAT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(617, 497);
            this.Controls.Add(this.btnAddCAT);
            this.Controls.Add(this.txtCATName);
            this.Controls.Add(this.lb_Title);
            this.Controls.Add(this.bunifuBtnExit);
            this.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FRM_ADDCAT";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_ADDCAT";
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuImageButton bunifuBtnExit;
        private System.Windows.Forms.Label lb_Title;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        public Bunifu.Framework.UI.BunifuThinButton2 btnAddCAT;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtCATName;
    }
}