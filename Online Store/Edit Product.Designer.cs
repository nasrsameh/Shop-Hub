namespace Online_Store
{
    partial class Edit_Product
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
            this.textBox_ProductName = new System.Windows.Forms.TextBox();
            this.textBox_Description = new System.Windows.Forms.TextBox();
            this.comboBox_Category = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button_ChooseImage = new System.Windows.Forms.Button();
            this.textBox_Stock = new System.Windows.Forms.TextBox();
            this.textBox_Price = new System.Windows.Forms.TextBox();
            this.button_EditProduct = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox_ProductName
            // 
            this.textBox_ProductName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_ProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_ProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ProductName.ForeColor = System.Drawing.Color.White;
            this.textBox_ProductName.Location = new System.Drawing.Point(44, 172);
            this.textBox_ProductName.Multiline = true;
            this.textBox_ProductName.Name = "textBox_ProductName";
            this.textBox_ProductName.Size = new System.Drawing.Size(364, 28);
            this.textBox_ProductName.TabIndex = 3;
            // 
            // textBox_Description
            // 
            this.textBox_Description.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Description.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Description.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Description.ForeColor = System.Drawing.Color.White;
            this.textBox_Description.Location = new System.Drawing.Point(44, 251);
            this.textBox_Description.Multiline = true;
            this.textBox_Description.Name = "textBox_Description";
            this.textBox_Description.Size = new System.Drawing.Size(362, 71);
            this.textBox_Description.TabIndex = 4;
            // 
            // comboBox_Category
            // 
            this.comboBox_Category.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(11)))), ((int)(((byte)(23)))));
            this.comboBox_Category.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Category.ForeColor = System.Drawing.Color.White;
            this.comboBox_Category.FormattingEnabled = true;
            this.comboBox_Category.Location = new System.Drawing.Point(42, 369);
            this.comboBox_Category.Name = "comboBox_Category";
            this.comboBox_Category.Size = new System.Drawing.Size(370, 32);
            this.comboBox_Category.TabIndex = 11;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Location = new System.Drawing.Point(463, 221);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(208, 171);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // button_ChooseImage
            // 
            this.button_ChooseImage.BackColor = System.Drawing.Color.Transparent;
            this.button_ChooseImage.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button_ChooseImage.FlatAppearance.BorderSize = 0;
            this.button_ChooseImage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_ChooseImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_ChooseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_ChooseImage.Location = new System.Drawing.Point(492, 418);
            this.button_ChooseImage.Name = "button_ChooseImage";
            this.button_ChooseImage.Size = new System.Drawing.Size(155, 39);
            this.button_ChooseImage.TabIndex = 13;
            this.button_ChooseImage.UseVisualStyleBackColor = false;
            this.button_ChooseImage.Click += new System.EventHandler(this.button_ChooseImage_Click);
            // 
            // textBox_Stock
            // 
            this.textBox_Stock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Stock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Stock.ForeColor = System.Drawing.Color.White;
            this.textBox_Stock.Location = new System.Drawing.Point(283, 446);
            this.textBox_Stock.Multiline = true;
            this.textBox_Stock.Name = "textBox_Stock";
            this.textBox_Stock.Size = new System.Drawing.Size(121, 28);
            this.textBox_Stock.TabIndex = 14;
            // 
            // textBox_Price
            // 
            this.textBox_Price.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.textBox_Price.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Price.ForeColor = System.Drawing.Color.White;
            this.textBox_Price.Location = new System.Drawing.Point(79, 446);
            this.textBox_Price.Multiline = true;
            this.textBox_Price.Name = "textBox_Price";
            this.textBox_Price.Size = new System.Drawing.Size(131, 28);
            this.textBox_Price.TabIndex = 15;
            // 
            // button_EditProduct
            // 
            this.button_EditProduct.BackColor = System.Drawing.Color.Transparent;
            this.button_EditProduct.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button_EditProduct.FlatAppearance.BorderSize = 0;
            this.button_EditProduct.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button_EditProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button_EditProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_EditProduct.Location = new System.Drawing.Point(40, 623);
            this.button_EditProduct.Name = "button_EditProduct";
            this.button_EditProduct.Size = new System.Drawing.Size(655, 40);
            this.button_EditProduct.TabIndex = 16;
            this.button_EditProduct.UseVisualStyleBackColor = false;
            this.button_EditProduct.Click += new System.EventHandler(this.button_EditProduct_Click_1);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(22, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 44);
            this.button1.TabIndex = 17;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // Edit_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Online_Store.Properties.Resources.WhatsApp_Image_2026_06_23_at_3_50_52_PM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(734, 681);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_EditProduct);
            this.Controls.Add(this.textBox_Price);
            this.Controls.Add(this.textBox_Stock);
            this.Controls.Add(this.button_ChooseImage);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox_Category);
            this.Controls.Add(this.textBox_Description);
            this.Controls.Add(this.textBox_ProductName);
            this.Name = "Edit_Product";
            this.Text = "Edit_Product";
            this.Load += new System.EventHandler(this.Edit_Product_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_ProductName;
        private System.Windows.Forms.TextBox textBox_Description;
        private System.Windows.Forms.ComboBox comboBox_Category;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button_ChooseImage;
        private System.Windows.Forms.TextBox textBox_Stock;
        private System.Windows.Forms.TextBox textBox_Price;
        private System.Windows.Forms.Button button_EditProduct;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button1;
    }
}