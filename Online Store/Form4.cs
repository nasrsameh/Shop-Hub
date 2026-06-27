using Online_StoreBus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store
{

    public partial class Form4 : Form
    {
        public DataRow drBuyer;
        public int BuyerID;
        public Form4(Form1 form)
        {
            InitializeComponent();

            drBuyer = form.dtBuyer.Rows[0];
            BuyerID = Convert.ToInt32(drBuyer["BuyerID"]);
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            label2.Text = (string)drBuyer["FullName"];
            label3.Text = (string)drBuyer["FullName"];
            contextMenuStrip1.ForeColor = Color.White;
            LoadData();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
        string FilterItem = "All";
        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            FilterItem = e.ClickedItem.ToString();
            label_Filter.Text = FilterItem;
            LoadData();
        }
        DataTable dtProducrFilter = new DataTable();
        public void LoadData()
        {
            if (FilterItem == "All")
                dtProducrFilter = clsBusiness_Product.GetAllProduct() ;
            else

                dtProducrFilter = clsBusiness_Product.GetAllProductByFilter( clsBusiness_Category.GetCategoryIDByCategoryName(FilterItem));

            if (dtProducrFilter != null)
            {
                Image BuyImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 8.38.57 AM.jpeg");
                Image AddCartImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 8.38.57 AM (1).jpeg");
                Image detailsImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-22 at 11.16.21 PM (1).jpeg");

                flowLayoutPanel1.Controls.Clear();
                foreach (DataRow row in dtProducrFilter.Rows)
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
                    lblPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.##");
                    lblPrice.Left = 430;
                    lblPrice.Top = 25;
                    lblPrice.Width = 80;
                    lblPrice.ForeColor = Color.White;
                    lblPrice.Font = new Font("Arial", 18, FontStyle.Bold);

                    Label lblStock = new Label();
                    lblStock.Text = row["Stock"].ToString();
                    lblStock.Left = 660;
                    lblStock.Top = 25;
                    lblStock.Width = 80;
                    lblStock.ForeColor = Color.White;
                    lblStock.Font = new Font("Arial", 18, FontStyle.Bold);

                    Label lblSold = new Label();
                    lblSold.Text = row["Sold"].ToString();
                    lblSold.Left = 890;
                    lblSold.Top = 25;
                    lblSold.Width = 80;
                    lblSold.ForeColor = Color.White;
                    lblSold.Font = new Font("Arial", 18, FontStyle.Bold);

                    Button btnBuy = new Button();
                    btnBuy.Text = "Edit";
                    btnBuy.Left = 1010;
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


                    Button btnAddCart = new Button();
                    btnAddCart.Text = "Delete";
                    btnAddCart.Left = 1100;
                    btnAddCart.Top = 20;
                    btnAddCart.Width = 60;
                    btnAddCart.Height = 40;
                    btnAddCart.Text = "";
                    btnAddCart.BackColor = Color.Transparent;
                    btnAddCart.ForeColor = Color.White;
                    btnAddCart.FlatAppearance.BorderSize = 0;
                    btnAddCart.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnAddCart.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnAddCart.FlatStyle = FlatStyle.Flat;
                    btnAddCart.BackgroundImage = AddCartImg;
                    btnAddCart.BackgroundImageLayout = ImageLayout.Zoom;

                    Button btnDetails = new Button();
                    btnDetails.Text = "Details";
                    btnDetails.Left = 1190;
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
                    btnAddCart.Tag = row["ProductID"];
                    btnDetails.Tag = row["ProductID"];

                    btnBuy.Click += btnBuy_Click;
                    btnAddCart.Click += btnAddCart_Click;
                    btnDetails.Click += btnDetails_Click;

                    line.Controls.Add(pic);
                    line.Controls.Add(lblName);
                    line.Controls.Add(lblPrice);
                    line.Controls.Add(lblStock);
                    line.Controls.Add(lblSold);

                    line.Controls.Add(btnBuy);
                    line.Controls.Add(btnAddCart);
                    line.Controls.Add(btnDetails);

                    flowLayoutPanel1.Controls.Add(line);
                }
            }
        }
        private void btnBuy_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int ProductID = Convert.ToInt32(btn.Tag);
            if (MessageBox.Show("Do you want to use a coupon", "Coupon", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                Use_Coupon_BuyerScreen form = new Use_Coupon_BuyerScreen(this, ProductID);
                form.ShowDialog();
            }
            else
            {
                Buy_BuyerScreen form = new Buy_BuyerScreen(this,ProductID);
                form.ShowDialog();
            }

        }
        private void btnAddCart_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int ProductID = Convert.ToInt32(btn.Tag);
            if (MessageBox.Show("Are you sure you want to add to cart?", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
               if( clsBusiness_Card.AddNewProduct(ProductID, BuyerID))
                    MessageBox.Show("Successfully added to your cart","",MessageBoxButtons.OK);
               else
                    MessageBox.Show("Item not added to cart", "", MessageBoxButtons.OK);
            }
            
        }
        private void btnDetails_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int ProductID = Convert.ToInt32(btn.Tag);
            ProductDetails_BuyerScreen form = new ProductDetails_BuyerScreen(ProductID,BuyerID);
            form.ShowDialog();
            
        }

        private void button_BeforeOrder_MouseEnter(object sender, EventArgs e)
        {
            button_BeforeOrder.FlatAppearance.BorderSize = 3;
        }

        private void button_BeforeOrder_MouseLeave(object sender, EventArgs e)
        {
            button_BeforeOrder.FlatAppearance.BorderSize = 0;
        }

        private void button_ShoppingCart_MouseEnter(object sender, EventArgs e)
        {
            button_ShoppingCart.FlatAppearance.BorderSize = 3;
        }

        private void button_ShoppingCart_MouseLeave(object sender, EventArgs e)
        {
            button_ShoppingCart.FlatAppearance.BorderSize = 0;
        }
        private void GetAllCategory()
        {
            SqlConnection con = new SqlConnection("Server=.;Database=OnlineStoreDB;Integrated Security=True;");

            string query = "SELECT CategoryID, CategoryName FROM Categories";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            contextMenuStrip1.Items.Clear();
            contextMenuStrip1.Items.Add("All");
            foreach (DataRow row in dt.Rows)
            {
                contextMenuStrip1.Items.Add(row["CategoryName"].ToString());
            }
        }
       
        private void button_Filter_MouseEnter(object sender, EventArgs e)
        {
            button2.FlatAppearance.BorderSize = 3;
        }

        private void button_Filter_MouseLeave(object sender, EventArgs e)
        {
            button2.FlatAppearance.BorderSize = 0;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(1200, 340);
            GetAllCategory();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           Buyer_Information form = new Buyer_Information(this);
            form.ShowDialog();
        }

        private void button_BeforeOrder_Click(object sender, EventArgs e)
        {
            BeforeOrder form = new BeforeOrder(this);
            form.ShowDialog(this);
        }
        
        private void button_ShoppingCart_Click(object sender, EventArgs e)
        {
            Cart form = new Cart(this);
            form.ShowDialog();
        }
    }
}
