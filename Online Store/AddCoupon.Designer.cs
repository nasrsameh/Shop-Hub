namespace Online_Store
{
    partial class AddCoupon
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
            this.textBox_Code = new System.Windows.Forms.TextBox();
            this.textBox_Discount = new System.Windows.Forms.TextBox();
            this.textBox_Date = new System.Windows.Forms.TextBox();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.button_AddCoupon = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_Code
            // 
            this.textBox_Code.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Code.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Code.ForeColor = System.Drawing.Color.White;
            this.textBox_Code.Location = new System.Drawing.Point(79, 191);
            this.textBox_Code.Multiline = true;
            this.textBox_Code.Name = "textBox_Code";
            this.textBox_Code.Size = new System.Drawing.Size(326, 28);
            this.textBox_Code.TabIndex = 3;
            // 
            // textBox_Discount
            // 
            this.textBox_Discount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Discount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Discount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Discount.ForeColor = System.Drawing.Color.White;
            this.textBox_Discount.Location = new System.Drawing.Point(79, 304);
            this.textBox_Discount.Multiline = true;
            this.textBox_Discount.Name = "textBox_Discount";
            this.textBox_Discount.Size = new System.Drawing.Size(326, 28);
            this.textBox_Discount.TabIndex = 4;
            this.textBox_Discount.TextChanged += new System.EventHandler(this.textBox_Discount_TextChanged);
            this.textBox_Discount.MouseLeave += new System.EventHandler(this.textBox_Discount_ML);
            // 
            // textBox_Date
            // 
            this.textBox_Date.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Date.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Date.ForeColor = System.Drawing.Color.White;
            this.textBox_Date.Location = new System.Drawing.Point(79, 409);
            this.textBox_Date.Multiline = true;
            this.textBox_Date.Name = "textBox_Date";
            this.textBox_Date.ReadOnly = true;
            this.textBox_Date.Size = new System.Drawing.Size(295, 28);
            this.textBox_Date.TabIndex = 5;
            this.textBox_Date.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox_Date_MouseClick);
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(285, 449);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 6;
            this.monthCalendar1.Visible = false;
            this.monthCalendar1.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthcalender_DateSelected);
            // 
            // button_AddCoupon
            // 
            this.button_AddCoupon.BackColor = System.Drawing.Color.Transparent;
            this.button_AddCoupon.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button_AddCoupon.FlatAppearance.BorderSize = 0;
            this.button_AddCoupon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_AddCoupon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_AddCoupon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AddCoupon.Location = new System.Drawing.Point(37, 613);
            this.button_AddCoupon.Name = "button_AddCoupon";
            this.button_AddCoupon.Size = new System.Drawing.Size(661, 44);
            this.button_AddCoupon.TabIndex = 8;
            this.button_AddCoupon.UseVisualStyleBackColor = false;
            this.button_AddCoupon.Click += new System.EventHandler(this.button_AddCoupon_Click);
            this.button_AddCoupon.MouseEnter += new System.EventHandler(this.button_AddCoupon_MouseEnter);
            this.button_AddCoupon.MouseLeave += new System.EventHandler(this.button_AddCoupon_MouseLeave);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(22, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 44);
            this.button1.TabIndex = 9;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(378, 409);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(25, 28);
            this.button2.TabIndex = 10;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // AddCoupon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Online_Store.Properties.Resources.WhatsApp_Image_2026_06_22_at_11_18_41_AM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(734, 681);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_AddCoupon);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.textBox_Date);
            this.Controls.Add(this.textBox_Discount);
            this.Controls.Add(this.textBox_Code);
            this.Name = "AddCoupon";
            this.Text = "AddCoupon";
            this.Load += new System.EventHandler(this.AddCoupon_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_Code;
        private System.Windows.Forms.TextBox textBox_Discount;
        private System.Windows.Forms.TextBox textBox_Date;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Button button_AddCoupon;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}