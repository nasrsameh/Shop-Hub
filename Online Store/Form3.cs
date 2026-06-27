using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Online_StoreBus;
using System.Diagnostics.Eventing.Reader;

namespace Online_Store
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void textBox_Email_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.ImageLocation == @"D:\Image2.png")
            {
                pictureBox1.Load(@"D:\Image1.png");
                textBox_PasswordC.PasswordChar = '\0';
            }
            else 
            {
                pictureBox1.Load(@"D:\Image2.png");
                textBox_PasswordC.PasswordChar = '•';
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (pictureBox2.ImageLocation == @"D:\Image2.png")
            {
                pictureBox2.Load(@"D:\Image1.png");
                textBox_Password.PasswordChar = '\0';
            }
            else
            {
                pictureBox2.Load(@"D:\Image2.png");
                textBox_Password.PasswordChar = '•';
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
          

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Load(@"D:\Image2.png");
            pictureBox2.Load(@"D:\Image2.png");
        }

       

        private void button_Seller_Click(object sender, EventArgs e)
        {

            button_Seller.FlatAppearance.BorderSize = 3;
            button_Seller.FlatAppearance.BorderColor = Color.Gold;
            button_UserChoose.FlatAppearance.BorderSize = 0;

        }

        private void button_UserChoose_Click_1(object sender, EventArgs e)
        {
            button_UserChoose.FlatAppearance.BorderSize = 3;
            button_UserChoose.FlatAppearance.BorderColor = Color.Gold;
            button_Seller.FlatAppearance.BorderSize = 0;
        }
        
        private void button_Create_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_FullName.Text) ||
                 string.IsNullOrWhiteSpace(textBox_Email.Text) ||
                 string.IsNullOrWhiteSpace(textBox_Phone.Text) ||
                 string.IsNullOrWhiteSpace(textBox_Address.Text) ||
                 string.IsNullOrWhiteSpace(textBox_Password.Text) ||
                 string.IsNullOrWhiteSpace(textBox_PasswordC.Text)||
                 textBox_FullName.ForeColor == Color.Gray||
                 textBox_Email.ForeColor == Color.Gray||
                 textBox_Address.ForeColor == Color.Gray||
                 textBox_Password.ForeColor == Color.Gray||
                 textBox_PasswordC.ForeColor == Color.Gray)
            {
                MessageBox.Show("Complete Data", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            else if (textBox_PasswordC.Text != textBox_Password.Text)
            {
                MessageBox.Show("Inorrect Password Confirmation", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (button_UserChoose.FlatAppearance.BorderSize == 3)
            {
                if (clsBusiness_Seller.IsFound(textBox_Email.Text))
                {
                    MessageBox.Show("This account is a duplicate of this account", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (clsBusiness_Buyer.AddNewBuyer(textBox_FullName.Text, textBox_Email.Text, textBox_Password.Text, textBox_Phone.Text, textBox_Address.Text))
                    MessageBox.Show("Successfully Added", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("The Addition Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }
            else if (button_Seller.FlatAppearance.BorderSize == 3)
            {
                if (clsBusiness_Seller.IsFound(textBox_Email.Text))
                {
                    MessageBox.Show("This account is a duplicate of this account", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if(clsBusiness_Seller.AddNewSeller(textBox_FullName.Text, textBox_Email.Text, textBox_Password.Text, textBox_Phone.Text, textBox_Address.Text))
                    MessageBox.Show("Successfully Added", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("The Addition Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            this.Close();
        }

        private void button_Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (pictureBox3.Image == null)
            {
                pictureBox3.Load(@"D:\WhatsApp Image 2026-06-19 at 11.09.43 PM.jpeg");
                
                
            }
            else
                pictureBox3.Image = null;
        }

        private void textBox_FullName_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_FullName.Text = "";
            textBox_FullName.ForeColor = Color.White;
            textBox_FullName.Font = new Font(textBox_FullName.Font, FontStyle.Bold);
        }

        private void textBox_Email_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_Email.Text = "";
            textBox_Email.ForeColor = Color.White;
            textBox_Email.Font = new Font(textBox_Email.Font, FontStyle.Bold);
        
        }

        private void textBox_Phone_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_Phone.Text = "";
            textBox_Phone.ForeColor = Color.White;
            textBox_Phone.Font = new Font(textBox_Phone.Font, FontStyle.Bold);
        }

        private void textBox_Address_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_Address.Text = "";
            textBox_Address.ForeColor = Color.White;
            textBox_Address.Font = new Font(textBox_Address.Font, FontStyle.Bold);
        }

        private void textBox_Password_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_Password.Text = "";
            textBox_Password.ForeColor = Color.White;
            textBox_Password.Font = new Font(textBox_Password.Font, FontStyle.Bold);
            textBox_Password.PasswordChar = '•';
        }

        private void textBox_PasswordC_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_PasswordC.Text = "";
            textBox_PasswordC.ForeColor = Color.White;
            textBox_PasswordC.Font = new Font(textBox_PasswordC.Font, FontStyle.Bold);
            textBox_PasswordC.PasswordChar = '•';
        }
    }

}
