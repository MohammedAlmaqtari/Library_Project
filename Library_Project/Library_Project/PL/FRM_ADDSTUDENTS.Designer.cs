namespace Library_Project.PL
{
    partial class FRM_ADDSTUDENTS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_ADDSTUDENTS));
            this.btnAddStudent = new Bunifu.Framework.UI.BunifuThinButton2();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSchoolName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtStudentLocation = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtٍStudentName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.lb_Title = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuBtnExit = new Bunifu.Framework.UI.BunifuImageButton();
            this.txtStudentPhone = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.ActiveBorderThickness = 1;
            this.btnAddStudent.ActiveCornerRadius = 20;
            this.btnAddStudent.ActiveFillColor = System.Drawing.Color.Maroon;
            this.btnAddStudent.ActiveForecolor = System.Drawing.Color.White;
            this.btnAddStudent.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddStudent.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAddStudent.BackColor = System.Drawing.Color.White;
            this.btnAddStudent.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddStudent.BackgroundImage")));
            this.btnAddStudent.ButtonText = "اضافة";
            this.btnAddStudent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddStudent.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnAddStudent.IdleBorderThickness = 1;
            this.btnAddStudent.IdleCornerRadius = 18;
            this.btnAddStudent.IdleFillColor = System.Drawing.Color.White;
            this.btnAddStudent.IdleForecolor = System.Drawing.Color.SeaGreen;
            this.btnAddStudent.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnAddStudent.Location = new System.Drawing.Point(120, 584);
            this.btnAddStudent.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(346, 62);
            this.btnAddStudent.TabIndex = 5;
            this.btnAddStudent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtStudentPhone);
            this.groupBox1.Controls.Add(this.txtSchoolName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtStudentLocation);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtٍStudentName);
            this.groupBox1.Controls.Add(this.lb_Title);
            this.groupBox1.Location = new System.Drawing.Point(56, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(481, 558);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "معلومات الطالب";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtSchoolName
            // 
            this.txtSchoolName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtSchoolName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSchoolName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtSchoolName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSchoolName.HintForeColor = System.Drawing.Color.Empty;
            this.txtSchoolName.HintText = "";
            this.txtSchoolName.isPassword = false;
            this.txtSchoolName.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtSchoolName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtSchoolName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtSchoolName.LineThickness = 5;
            this.txtSchoolName.Location = new System.Drawing.Point(6, 467);
            this.txtSchoolName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtSchoolName.Name = "txtSchoolName";
            this.txtSchoolName.Size = new System.Drawing.Size(463, 44);
            this.txtSchoolName.TabIndex = 8;
            this.txtSchoolName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(278, 432);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "اسم المدرسة/ القسم";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(349, 322);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 29);
            this.label2.TabIndex = 7;
            this.label2.Text = "رقم الهاتف";
            // 
            // txtStudentLocation
            // 
            this.txtStudentLocation.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtStudentLocation.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStudentLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtStudentLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtStudentLocation.HintForeColor = System.Drawing.Color.Empty;
            this.txtStudentLocation.HintText = "";
            this.txtStudentLocation.isPassword = false;
            this.txtStudentLocation.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtStudentLocation.LineIdleColor = System.Drawing.Color.Gray;
            this.txtStudentLocation.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtStudentLocation.LineThickness = 5;
            this.txtStudentLocation.Location = new System.Drawing.Point(6, 238);
            this.txtStudentLocation.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtStudentLocation.Name = "txtStudentLocation";
            this.txtStudentLocation.Size = new System.Drawing.Size(457, 44);
            this.txtStudentLocation.TabIndex = 6;
            this.txtStudentLocation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(351, 194);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 29);
            this.label1.TabIndex = 5;
            this.label1.Text = "موقع الطالب";
            // 
            // txtٍStudentName
            // 
            this.txtٍStudentName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtٍStudentName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtٍStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtٍStudentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtٍStudentName.HintForeColor = System.Drawing.Color.Empty;
            this.txtٍStudentName.HintText = "";
            this.txtٍStudentName.isPassword = false;
            this.txtٍStudentName.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtٍStudentName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtٍStudentName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtٍStudentName.LineThickness = 5;
            this.txtٍStudentName.Location = new System.Drawing.Point(6, 119);
            this.txtٍStudentName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtٍStudentName.Name = "txtٍStudentName";
            this.txtٍStudentName.Size = new System.Drawing.Size(463, 44);
            this.txtٍStudentName.TabIndex = 4;
            this.txtٍStudentName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lb_Title
            // 
            this.lb_Title.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lb_Title.AutoSize = true;
            this.lb_Title.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Title.Location = new System.Drawing.Point(361, 84);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(101, 29);
            this.lb_Title.TabIndex = 3;
            this.lb_Title.Text = "اسم الطالب";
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
            // txtStudentPhone
            // 
            this.txtStudentPhone.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtStudentPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStudentPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtStudentPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtStudentPhone.HintForeColor = System.Drawing.Color.Empty;
            this.txtStudentPhone.HintText = "";
            this.txtStudentPhone.isPassword = false;
            this.txtStudentPhone.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtStudentPhone.LineIdleColor = System.Drawing.Color.Gray;
            this.txtStudentPhone.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtStudentPhone.LineThickness = 5;
            this.txtStudentPhone.Location = new System.Drawing.Point(6, 357);
            this.txtStudentPhone.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtStudentPhone.Name = "txtStudentPhone";
            this.txtStudentPhone.Size = new System.Drawing.Size(463, 44);
            this.txtStudentPhone.TabIndex = 8;
            this.txtStudentPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FRM_ADDSTUDENTS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(553, 663);
            this.Controls.Add(this.bunifuBtnExit);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAddStudent);
            this.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FRM_ADDSTUDENTS";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_ADDSTUDENTS";
            
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuBtnExit)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public Bunifu.Framework.UI.BunifuThinButton2 btnAddStudent;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lb_Title;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtSchoolName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtٍStudentName;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtStudentLocation;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuImageButton bunifuBtnExit;
        public Bunifu.Framework.UI.BunifuMaterialTextbox txtStudentPhone;
    }
}