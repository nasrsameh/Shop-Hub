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
    public partial class AddRating : Form
    {
        int ProductID;
        int BuyerID;
        public AddRating(int productID, int buyerID)
        {
            InitializeComponent();
            ProductID = productID;
            BuyerID = buyerID;
        }

        Image SilentStarImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-26 at 12.46.34 AM.jpeg");
        Image EmptyStarImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-26 at 12.46.35 AM.jpeg");
        int Star = 0;
        private void DeleteAllImages()
        {
            pictureBox5.Image = EmptyStarImg;
            pictureBox4.Image = EmptyStarImg;
            pictureBox3.Image = EmptyStarImg;
            pictureBox2.Image = EmptyStarImg;
            pictureBox1.Image = EmptyStarImg;
            Star = 0;
        }
        

        private void button_AddProduct_Click(object sender, EventArgs e)
        {
            
            clsBusiness_Rating.AddNewRating(BuyerID, ProductID, Star);
            MessageBox.Show("Rating added successfully");
            
        }

        private void AddRating_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
            pictureBox5.Image = SilentStarImg;
            pictureBox4.Image = SilentStarImg;
            pictureBox3.Image = SilentStarImg;
            pictureBox2.Image = SilentStarImg;
            pictureBox1.Image = SilentStarImg;
            Star = 5;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            
            pictureBox5.Image = EmptyStarImg;
            pictureBox4.Image = SilentStarImg;
            pictureBox3.Image = SilentStarImg;
            pictureBox2.Image = SilentStarImg;
            pictureBox1.Image = SilentStarImg;
            Star = 4;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = EmptyStarImg;
            pictureBox4.Image = EmptyStarImg;
            pictureBox3.Image = SilentStarImg;
            pictureBox2.Image = SilentStarImg;
            pictureBox1.Image = SilentStarImg;
            Star = 3;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = EmptyStarImg;
            pictureBox4.Image = EmptyStarImg;
            pictureBox3.Image = EmptyStarImg;
            pictureBox2.Image = SilentStarImg;
            pictureBox1.Image = SilentStarImg;
            Star = 2;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = EmptyStarImg;
            pictureBox4.Image = EmptyStarImg;
            pictureBox3.Image = EmptyStarImg;
            pictureBox2.Image = EmptyStarImg;
            pictureBox1.Image = SilentStarImg;
            Star = 1;
        }
    }
}
