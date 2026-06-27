namespace Online_Store
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.textBox_Email = new System.Windows.Forms.TextBox();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.button_UserChoose = new System.Windows.Forms.Button();
            this.button_Seller = new System.Windows.Forms.Button();
            this.button_Login = new System.Windows.Forms.Button();
            this.button_SignUp = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox_Email
            // 
            this.textBox_Email.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
            this.textBox_Email.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Email.ForeColor = System.Drawing.Color.White;
            this.textBox_Email.Location = new System.Drawing.Point(811, 178);
            this.textBox_Email.Multiline = true;
            this.textBox_Email.Name = "textBox_Email";
            this.textBox_Email.Size = new System.Drawing.Size(422, 45);
            this.textBox_Email.TabIndex = 0;
            this.textBox_Email.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox_Email_MouseClick);
            // 
            // textBox_Password
            // 
            this.textBox_Password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
            this.textBox_Password.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Password.ForeColor = System.Drawing.Color.White;
            this.textBox_Password.Location = new System.Drawing.Point(810, 253);
            this.textBox_Password.Multiline = true;
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.PasswordChar = '•';
            this.textBox_Password.Size = new System.Drawing.Size(382, 45);
            this.textBox_Password.TabIndex = 1;
            this.textBox_Password.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox_Password_MouseClick);
            // 
            // button_UserChoose
            // 
            this.button_UserChoose.BackColor = System.Drawing.Color.Transparent;
            this.button_UserChoose.FlatAppearance.BorderSize = 0;
            this.button_UserChoose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_UserChoose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_UserChoose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_UserChoose.ForeColor = System.Drawing.Color.Transparent;
            this.button_UserChoose.Location = new System.Drawing.Point(761, 362);
            this.button_UserChoose.Name = "button_UserChoose";
            this.button_UserChoose.Size = new System.Drawing.Size(226, 151);
            this.button_UserChoose.TabIndex = 2;
            this.button_UserChoose.UseVisualStyleBackColor = false;
            this.button_UserChoose.Click += new System.EventHandler(this.button_UserChoose_Click);
            // 
            // button_Seller
            // 
            this.button_Seller.BackColor = System.Drawing.Color.Transparent;
            this.button_Seller.FlatAppearance.BorderSize = 0;
            this.button_Seller.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_Seller.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_Seller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Seller.ForeColor = System.Drawing.Color.Transparent;
            this.button_Seller.Location = new System.Drawing.Point(1003, 362);
            this.button_Seller.Name = "button_Seller";
            this.button_Seller.Size = new System.Drawing.Size(240, 151);
            this.button_Seller.TabIndex = 3;
            this.button_Seller.UseVisualStyleBackColor = false;
            this.button_Seller.Click += new System.EventHandler(this.button_Seller_Click);
            // 
            // button_Login
            // 
            this.button_Login.BackColor = System.Drawing.Color.Transparent;
            this.button_Login.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_Login.FlatAppearance.BorderSize = 0;
            this.button_Login.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_Login.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Login.ForeColor = System.Drawing.Color.Transparent;
            this.button_Login.Location = new System.Drawing.Point(743, 532);
            this.button_Login.Name = "button_Login";
            this.button_Login.Size = new System.Drawing.Size(507, 78);
            this.button_Login.TabIndex = 4;
            this.button_Login.UseVisualStyleBackColor = false;
            this.button_Login.Click += new System.EventHandler(this.button_Login_Click);
            // 
            // button_SignUp
            // 
            this.button_SignUp.BackColor = System.Drawing.Color.Transparent;
            this.button_SignUp.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_SignUp.FlatAppearance.BorderSize = 0;
            this.button_SignUp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_SignUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_SignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_SignUp.ForeColor = System.Drawing.Color.Transparent;
            this.button_SignUp.Location = new System.Drawing.Point(1051, 644);
            this.button_SignUp.Name = "button_SignUp";
            this.button_SignUp.Size = new System.Drawing.Size(69, 41);
            this.button_SignUp.TabIndex = 5;
            this.button_SignUp.UseVisualStyleBackColor = false;
            this.button_SignUp.Click += new System.EventHandler(this.button_SignUp_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.ErrorImage = global::Online_Store.Properties.Resources.Image2;
            this.pictureBox1.Image = global::Online_Store.Properties.Resources.Image2;
            this.pictureBox1.Location = new System.Drawing.Point(1197, 258);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 33);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(16)))), ((int)(((byte)(26)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(215)))), ((int)(((byte)(218)))));
            this.label1.Location = new System.Drawing.Point(841, 424);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 24);
            this.label1.TabIndex = 7;
            this.label1.Text = "Buyer";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button_SignUp);
            this.Controls.Add(this.button_Login);
            this.Controls.Add(this.button_Seller);
            this.Controls.Add(this.button_UserChoose);
            this.Controls.Add(this.textBox_Password);
            this.Controls.Add(this.textBox_Email);
            this.Name = "Form1";
            this.Text = "Login Interface";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_Email;
        private System.Windows.Forms.TextBox textBox_Password;
        private System.Windows.Forms.Button button_UserChoose;
        private System.Windows.Forms.Button button_Seller;
        private System.Windows.Forms.Button button_Login;
        private System.Windows.Forms.Button button_SignUp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
    }
}

