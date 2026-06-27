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
    public partial class Cart : Form
    {
        DataTable data = new DataTable();
        public int BuyerID;
        public Cart(Form4 form)
        {
            InitializeComponent();
            data = clsBusiness_Card.GetAllProduct(form.BuyerID);
            BuyerID = form.BuyerID;
        }

        private void LoadData()
        {
            data = clsBusiness_Card.GetAllProduct(BuyerID);
            Image BuyImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 8.38.57 AM.jpeg");
            Image DeleteCartImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 11.42.03 PM.jpeg");
            Image detailsImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-22 at 11.16.21 PM (1).jpeg");

            flowLayoutPanel1.Controls.Clear();
            if (data == null)
                MessageBox.Show("Null");
            foreach (DataRow row in data.Rows)
                {
                    Panel line = new Panel();
                    line.Width = flowLayoutPanel1.Width - 25;
                    line.Height = 80;
                    line.BorderStyle = BorderStyle.FixedSingle;

                    PictureBox pic = new PictureBox();
                    pic.Width = 60;
                    pic.Height = 60;
                    pic.Left = 10;
                    pic.Top = 10;
                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                    pic.Image = Image.FromFile(row["ImagePath"].ToString());

                    Label lblName = new Label();
        lblName.Text = row["ProductName"].ToString();
        lblName.Left = 90;
                    lblName.Top = 25;
                    lblName.Width = 150;
                    lblName.ForeColor = Color.White;
                    lblName.Font = new Font("Arial", 18, FontStyle.Bold);

        Label lblPrice = new Label();
                if (row["Price"] != DBNull.Value)
                {
                    lblPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.##");
                }
                else
                {
                    lblPrice.Text = "0";
                }
                lblPrice.Left = 440;
                    lblPrice.Top = 25;
                    lblPrice.Width = 80;
                    lblPrice.ForeColor = Color.White;
                    lblPrice.Font = new Font("Arial", 18, FontStyle.Bold);

       

        Button btnBuy = new Button();
        btnBuy.Text = "Buy";
                    btnBuy.Left = 900;
                    btnBuy.Top = 20;
                    btnBuy.Width = 60;
                    btnBuy.Height = 40;
                    btnBuy.Text = "";
                    btnBuy.BackColor = Color.Transparent;
                    btnBuy.ForeColor = Color.White;
                    btnBuy.FlatAppearance.BorderSize = 0;
                    btnBuy.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnBuy.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnBuy.FlatStyle = FlatStyle.Flat;
               
                btnBuy.BackgroundImage = BuyImg;
                    btnBuy.BackgroundImageLayout = ImageLayout.Zoom;


                    Button btnDeleteCart = new Button();
        btnDeleteCart.Text = "Delete";
                btnDeleteCart.Left = 1000;
                btnDeleteCart.Top = 20;
                    btnDeleteCart.Width = 60;
                    btnDeleteCart.Height = 40;
                    btnDeleteCart.Text = "";
                    btnDeleteCart.BackColor = Color.Transparent;
                    btnDeleteCart.ForeColor = Color.White;
                    btnDeleteCart.FlatAppearance.BorderSize = 0;
                    btnDeleteCart.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnDeleteCart.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnDeleteCart.FlatStyle = FlatStyle.Flat;
                    btnDeleteCart.BackgroundImage = DeleteCartImg;
                    btnDeleteCart.BackgroundImageLayout = ImageLayout.Zoom;

                    Button btnDetails = new Button();
        btnDetails.Text = "Details";
                    btnDetails.Left = 1090;
                    btnDetails.Top = 20;
                    btnDetails.Width = 60;
                    btnDetails.Height = 40;
                    btnDetails.Text = "";
                    btnDetails.BackColor = Color.Transparent;
                    btnDetails.ForeColor = Color.White;
                    btnDetails.FlatAppearance.BorderSize = 0;
                    btnDetails.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnDetails.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnDetails.FlatStyle = FlatStyle.Flat;
                    btnDetails.BackgroundImage = detailsImg;
                    btnDetails.BackgroundImageLayout = ImageLayout.Zoom;

                    btnBuy.Tag = row["ProductID"];
                    btnDeleteCart.Tag = row["ProductID"];
                    btnDetails.Tag = row["ProductID"];

                    btnBuy.Click += btnBuy_Click;
                    btnDeleteCart.Click += btnDeleteCart_Click;
                    btnDetails.Click += btnDetails_Click;

                    line.Controls.Add(pic);
                    line.Controls.Add(lblName);
                    line.Controls.Add(lblPrice);
                  
                    line.Controls.Add(btnBuy);
                    line.Controls.Add(btnDeleteCart);
                    line.Controls.Add(btnDetails);

                    flowLayoutPanel1.Controls.Add(line);
                }
        }
        private void btnBuy_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int ProductID = Convert.ToInt32(btn.Tag);
            if (MessageBox.Show("Do you want to use a coupon", "Coupon", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Use_Coupon form = new Use_Coupon(this, ProductID);
                form.ShowDialog();
            }
            else
            {
                Buy1 form = new Buy1(this, ProductID);
                form.ShowDialog();
            }
           
        }
        private void btnDeleteCart_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int ProductID = Convert.ToInt32(btn.Tag);
            if (clsBusiness_Card.Delete(ProductID))
                MessageBox.Show("Deleted Successfully ");
        
        LoadData();
        }
        private void btnDetails_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int ProductID = Convert.ToInt32(btn.Tag);
            ProductDetails form = new ProductDetails(ProductID);
            form.ShowDialog();
            LoadData();
        }

        private void Cart_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
