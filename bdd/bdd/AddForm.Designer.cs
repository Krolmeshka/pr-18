namespace bdd
{
    partial class AddForm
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
            this.tbP = new System.Windows.Forms.Label();
            this.tbM = new System.Windows.Forms.Label();
            this.tbPh = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbN = new System.Windows.Forms.Label();
            this.tbPhoto = new System.Windows.Forms.TextBox();
            this.tbMail = new System.Windows.Forms.TextBox();
            this.tbPhone = new System.Windows.Forms.TextBox();
            this.AddBtn = new System.Windows.Forms.Button();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbP);
            this.groupBox1.Controls.Add(this.tbM);
            this.groupBox1.Controls.Add(this.tbPh);
            this.groupBox1.Controls.Add(this.tbName);
            this.groupBox1.Controls.Add(this.tbN);
            this.groupBox1.Controls.Add(this.tbPhoto);
            this.groupBox1.Controls.Add(this.tbMail);
            this.groupBox1.Controls.Add(this.tbPhone);
            this.groupBox1.Location = new System.Drawing.Point(15, 28);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(196, 158);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Добавление записи";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // tbP
            // 
            this.tbP.AutoSize = true;
            this.tbP.Location = new System.Drawing.Point(10, 124);
            this.tbP.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tbP.Name = "tbP";
            this.tbP.Size = new System.Drawing.Size(38, 13);
            this.tbP.TabIndex = 7;
            this.tbP.Text = "Фото:";
            // 
            // tbM
            // 
            this.tbM.AutoSize = true;
            this.tbM.Location = new System.Drawing.Point(10, 94);
            this.tbM.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tbM.Name = "tbM";
            this.tbM.Size = new System.Drawing.Size(38, 13);
            this.tbM.TabIndex = 6;
            this.tbM.Text = "E-mail:";
            // 
            // tbPh
            // 
            this.tbPh.AutoSize = true;
            this.tbPh.Location = new System.Drawing.Point(10, 62);
            this.tbPh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tbPh.Name = "tbPh";
            this.tbPh.Size = new System.Drawing.Size(55, 13);
            this.tbPh.TabIndex = 5;
            this.tbPh.Text = "Телефон:";
            this.tbPh.Click += new System.EventHandler(this.tbPhone_Click);
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(70, 27);
            this.tbName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(105, 20);
            this.tbName.TabIndex = 2;
            // 
            // tbN
            // 
            this.tbN.AutoSize = true;
            this.tbN.Location = new System.Drawing.Point(10, 32);
            this.tbN.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tbN.Name = "tbN";
            this.tbN.Size = new System.Drawing.Size(32, 13);
            this.tbN.TabIndex = 4;
            this.tbN.Text = "Имя:";
            this.tbN.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbPhoto
            // 
            this.tbPhoto.Location = new System.Drawing.Point(70, 119);
            this.tbPhoto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPhoto.Name = "tbPhoto";
            this.tbPhoto.Size = new System.Drawing.Size(105, 20);
            this.tbPhoto.TabIndex = 3;
            // 
            // tbMail
            // 
            this.tbMail.Location = new System.Drawing.Point(70, 89);
            this.tbMail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbMail.Name = "tbMail";
            this.tbMail.Size = new System.Drawing.Size(105, 20);
            this.tbMail.TabIndex = 0;
            // 
            // tbPhone
            // 
            this.tbPhone.Location = new System.Drawing.Point(70, 57);
            this.tbPhone.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPhone.Name = "tbPhone";
            this.tbPhone.Size = new System.Drawing.Size(105, 20);
            this.tbPhone.TabIndex = 1;
            this.tbPhone.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // AddBtn
            // 
            this.AddBtn.Location = new System.Drawing.Point(27, 199);
            this.AddBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(80, 19);
            this.AddBtn.TabIndex = 8;
            this.AddBtn.Text = "Добавить";
            this.AddBtn.UseVisualStyleBackColor = true;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // CloseBtn
            // 
            this.CloseBtn.Location = new System.Drawing.Point(121, 199);
            this.CloseBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(79, 19);
            this.CloseBtn.TabIndex = 9;
            this.CloseBtn.Text = "Закрыть";
            this.CloseBtn.UseVisualStyleBackColor = true;
            this.CloseBtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(242, 251);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.AddBtn);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AddForm";
            this.Text = "AddForm";
            this.Load += new System.EventHandler(this.AddForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbMail;
        private System.Windows.Forms.TextBox tbPhone;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbPhoto;
        private System.Windows.Forms.Label tbN;
        private System.Windows.Forms.Label tbPh;
        private System.Windows.Forms.Label tbM;
        private System.Windows.Forms.Label tbP;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button CloseBtn;
    }
}