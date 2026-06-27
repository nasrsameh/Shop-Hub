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
    public partial class ProductDetails_BuyerScreen : Form
    {
        public int ProductID;
        public int BuyerID;
        public ProductDetails_BuyerScreen(int ProductID,int BuyerID)
        {
            InitializeComponent();
            this.ProductID = ProductID;
            this.BuyerID = BuyerID;
        }

        private void textBox_Sold_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Add_ME(object sender, EventArgs e)
        {
            button_Add.FlatAppearance.BorderSize = 3;
        }

        private void button_Add_ML(object sender, EventArgs e)
        {
            button_Add.FlatAppearance.BorderSize = 0;
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            AddRating form = new AddRating(ProductID,BuyerID);
            form.ShowDialog();
            LoadData();
        }
        private void AddCustomer(Panel line, DataRow row, int left, Image silentStarImg, Image emptyStarImg)
        {
            PictureBox pic = new PictureBox();
            pic.Width = 60;
            pic.Height = 60;
            pic.Left = left;
            pic.Top = 10;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.Image = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 3.22.32 AM.jpeg");

            Label lblName = new Label();
            lblName.Text = row["FullName"].ToString();
            lblName.Left = left + 70;
            lblName.Top = 10;
            lblName.Width = 150;
            lblName.ForeColor = Color.White;
            lblName.Font = new Font("Arial", 12, FontStyle.Bold);

            line.Controls.Add(pic);
            line.Controls.Add(lblName);

            int stars = Convert.ToInt32(row["Star"]);

            for (int s = 1; s <= 5; s++)
            {
                PictureBox star = new PictureBox();
                star.Width = 18;
                star.Height = 18;
                star.Left = left + 70 + (s - 1) * 20;
                star.Top = 40;
                star.SizeMode = PictureBoxSizeMode.StretchImage;

                star.Image = (s <= stars) ? silentStarImg : emptyStarImg;

                line.Controls.Add(star);
            }
        }
        private void LoadData()
        {
            DataTable dataRatings = clsBusiness_Rating.GetAllRatings(ProductID);

            Image SilentStarImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-26 at 12.46.34 AM.jpeg");
            Image EmptyStarImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-26 at 12.46.35 AM.jpeg");

            flowLayoutPanel1.Controls.Clear();

            if (dataRatings == null || dataRatings.Rows.Count == 0)
                return;

            for (int i = 0; i < dataRatings.Rows.Count; i += 3)
            {
                Panel line = new Panel();
                line.Width = flowLayoutPanel1.Width - 25;
                line.Height = 90;
                line.BorderStyle = BorderStyle.FixedSingle;


                AddCustomer(line, dataRatings.Rows[i], 10,
                    SilentStarImg, EmptyStarImg);


                if (i + 1 < dataRatings.Rows.Count)
                {
                    AddCustomer(line, dataRatings.Rows[i + 1],
                        line.Width / 3 + 10,
                        SilentStarImg, EmptyStarImg);
                }


                if (i + 2 < dataRatings.Rows.Count)
                {
                    AddCustomer(line, dataRatings.Rows[i + 2],
                        (line.Width * 2 / 3) + 10,
                        SilentStarImg, EmptyStarImg);
                }

                flowLayoutPanel1.Controls.Add(line);
            }
        }
        private void ProductDetails_BuyerScreen_Load(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();
            dataTable = clsBusiness_Product.GetProduct(ProductID);

            foreach (DataRow dr in dataTable.Rows)
            {
                textBox_ProductName.Text = dr["ProductName"].ToString();
                textBox_Description.Text = dr["Description"].ToString();
                textBox_Price.Text = Convert.ToString(dr["Price"]);
                textBox_Category.Text = clsBusiness_Category.GetCategoryNameByCategoryID(Convert.ToInt32(dr["CategoryID"]));
                textBox_Stock.Text = dr["Stock"].ToString();
                textBox_Sold.Text = dr["Sold"].ToString();
                pictureBox1.Image = Image.FromFile(dr["ImagePath"].ToString());

            }
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
