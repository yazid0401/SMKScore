namespace Esemka_Store
{
    partial class AdminMenu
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnManageSubject = new System.Windows.Forms.Button();
            this.btnManageStudent = new System.Windows.Forms.Button();
            this.btnManageTeacher = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.UserLabel = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnManageSubject);
            this.groupBox1.Controls.Add(this.btnManageStudent);
            this.groupBox1.Controls.Add(this.btnManageTeacher);
            this.groupBox1.Location = new System.Drawing.Point(61, 130);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(372, 217);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Master Data";
            // 
            // btnManageSubject
            // 
            this.btnManageSubject.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnManageSubject.Location = new System.Drawing.Point(43, 158);
            this.btnManageSubject.Name = "btnManageSubject";
            this.btnManageSubject.Size = new System.Drawing.Size(284, 43);
            this.btnManageSubject.TabIndex = 0;
            this.btnManageSubject.Text = "Manage Subject";
            this.btnManageSubject.UseVisualStyleBackColor = false;
            this.btnManageSubject.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnManageStudent
            // 
            this.btnManageStudent.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnManageStudent.Location = new System.Drawing.Point(43, 97);
            this.btnManageStudent.Name = "btnManageStudent";
            this.btnManageStudent.Size = new System.Drawing.Size(284, 43);
            this.btnManageStudent.TabIndex = 0;
            this.btnManageStudent.Text = "Manage Student";
            this.btnManageStudent.UseVisualStyleBackColor = false;
            this.btnManageStudent.Click += new System.EventHandler(this.btnManageStudent_Click);
            // 
            // btnManageTeacher
            // 
            this.btnManageTeacher.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnManageTeacher.Location = new System.Drawing.Point(43, 36);
            this.btnManageTeacher.Name = "btnManageTeacher";
            this.btnManageTeacher.Size = new System.Drawing.Size(284, 43);
            this.btnManageTeacher.TabIndex = 0;
            this.btnManageTeacher.Text = "Manage Teacher";
            this.btnManageTeacher.UseVisualStyleBackColor = false;
            this.btnManageTeacher.Click += new System.EventHandler(this.btnManageTeacher_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome,";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // UserLabel
            // 
            this.UserLabel.AutoSize = true;
            this.UserLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserLabel.Location = new System.Drawing.Point(142, 74);
            this.UserLabel.Name = "UserLabel";
            this.UserLabel.Size = new System.Drawing.Size(57, 20);
            this.UserLabel.TabIndex = 1;
            this.UserLabel.Text = "[User]";
            this.UserLabel.Click += new System.EventHandler(this.label1_Click);
            // 
            // AdminMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(496, 431);
            this.Controls.Add(this.UserLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "AdminMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminMenu";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminMenu_FormClosed);
            this.Load += new System.EventHandler(this.AdminMenu_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnManageTeacher;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnManageSubject;
        private System.Windows.Forms.Button btnManageStudent;
        private System.Windows.Forms.Label UserLabel;
    }
}