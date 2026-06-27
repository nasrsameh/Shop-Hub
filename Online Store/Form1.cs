using Online_StoreBus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button_UserChoose_Click(object sender, EventArgs e)
        {
            button_UserChoose.FlatAppearance.BorderSize = 3;
            button_UserChoose.FlatAppearance.BorderColor = Color.Gold;
            button_Seller.FlatAppearance.BorderSize = 0;
        }

        private void button_Seller_Click(object sender, EventArgs e)
        {
          
                button_Seller.FlatAppearance.BorderSize = 3;
                button_Seller.FlatAppearance.BorderColor = Color.Gold;
                button_UserChoose.FlatAppearance.BorderSize = 0;
            
        }

        private void button_SignUp_Click(object sender, EventArgs e)
        {
            Form form = new Form3();
            form.ShowDialog();
        }
        private bool IsTrue()
        {
            return (button_UserChoose.FlatAppearance.BorderSize == 3 || button_Seller.FlatAppearance.BorderSize == 3);
        }
        public DataTable dtBuyer = new DataTable();
        public DataTable dtSeller = new DataTable();

        private void button_Login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_Password.Text)||textBox_Password.ForeColor==Color.Gray
                || string.IsNullOrWhiteSpace (textBox_Email.Text)||textBox_Email.ForeColor==Color.Gray || !IsTrue())
            {
                MessageBox.Show("Complate Data","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (button_Seller.FlatAppearance.BorderSize == 3)
            {
                if (clsBusiness_Seller.GetSeller(textBox_Email.Text, textBox_Password.Text) != null&& clsBusiness_Seller.GetSeller(textBox_Email.Text, textBox_Password.Text).Rows.Count>0)
                {
                    dtSeller = clsBusiness_Seller.GetSeller(textBox_Email.Text, textBox_Password.Text);
                    Form form = new Form_Seller(this);
                    form.ShowDialog();
                }
                else
                    MessageBox.Show("Seller Does Not Exist", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (button_UserChoose.FlatAppearance.BorderSize == 3)
            {
                if (clsBusiness_Buyer.GetBuyer(textBox_Email.Text, textBox_Password.Text) != null&&clsBusiness_Buyer.GetBuyer(textBox_Email.Text, textBox_Password.Text).Rows.Count>0)
                {
                    dtBuyer = clsBusiness_Buyer.GetBuyer(textBox_Email.Text, textBox_Password.Text);
                    Form form = new Form4(this);
                    form.ShowDialog(this);
                }
                    else
                    MessageBox.Show("Buyer Does Not Exist","Login Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.ImageLocation == @"D:\Image2.png")
            {
                pictureBox1.Load(@"D:\Image1.png");
                textBox_Password.PasswordChar = '\0';
            }
            else
            {
                pictureBox1.Load(@"D:\Image2.png");
                textBox_Password.PasswordChar = '•';
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox_Email.Text = "Email";
            textBox_Email.ForeColor = Color.Gray;
            textBox_Password.Text = "Password";
            textBox_Password.ForeColor = Color.Gray;
            textBox_Password.PasswordChar = '\0';

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Load(@"D:\Image2.png");
        }

      

        private void textBox_Email_MouseClick(object sender, MouseEventArgs e)
        {
            textBox_Email.Text = "";
            textBox_Email.ForeColor = Color.White;
            textBox_Email.Font = new Font(textBox_Email.Font, FontStyle.Bold);
        
        }

        private void textBox_Password_MouseClick(object sender, MouseEventArgs e)
        { 
            textBox_Password.Text = "";
            textBox_Password.ForeColor = Color.White;
            textBox_Password.PasswordChar = '•';
            textBox_Password.Font = new Font(textBox_Password.Font, FontStyle.Bold);
        }
    }
}
