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
    public partial class Form_Seller : Form
    {
        public DataTable dtSeller = new DataTable();
        public DataTable dtProduct = new DataTable();
        public DataTable dtProducrFilter = new DataTable();
        public Form_Seller(Form1 form1)
        {
            InitializeComponent();

            dtSeller = form1.dtSeller;

            SellerID();

            dtProduct = clsBusiness_Product.GetAllProductBySellerID(SellerIDV);
        }
        public int SellerIDV;
        void SellerID()
        {
            DataRow[] resultRow;
            resultRow = dtSeller.Select("1=1");
            foreach (DataRow row in resultRow)
            {
                SellerIDV = Convert.ToInt32(row["SellerID"]);
            }
        }
        string FilterItem = "All";
        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            FilterItem  = e.ClickedItem.ToString();
            label_Filter.Text = FilterItem;
            LoadData();
        }
        private void GetTotalReveune()
        {
            label_TotalRevenue.Text = clsBusiness_Order.GetTotalReveune(SellerIDV).ToString();
        }
        private void button_AddProduct_MouseEnter(object sender, EventArgs e)
        {
            
            button_AddProduct.FlatAppearance.BorderSize = 3;
        }

        private void button_AddProduct_MouseLeave(object sender, EventArgs e)
        {
            
            button_AddProduct.FlatAppearance.BorderSize = 0;
        }
        private void GetTotalRevenue()
        {
            
        }
        private void button_AddProduct_Click(object sender, EventArgs e)
        {
            AddProduct form = new AddProduct(this);
            form.ShowDialog();
            dtProduct = clsBusiness_Product.GetAllProductBySellerID(SellerIDV);

            LoadData();
            GetTotalProducts();
        }
        private void GetTotalProducts()
        {
            label_TotalProduct.Text=clsBusiness_Product.GetTotalProducts(SellerIDV).ToString();
        }
        private void button_AddCoupon_MouseEnter(object sender, EventArgs e)
        {
            button_AddCoupon.FlatAppearance.BorderSize=3;
        }

        private void button_AddCoupon_MouseLeave(object sender, EventArgs e)
        {
            button_AddCoupon.FlatAppearance.BorderSize = 0;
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

        
        private void button_Filter_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(1200, 340);
            GetAllCategory();
           
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            if (FilterItem == "All")
                dtProducrFilter = clsBusiness_Product.GetAllProductBySellerID(SellerIDV);
            else
                dtProducrFilter = clsBusiness_Product.GetAllProductBySellerIDFilter(
                    SellerIDV,
                    clsBusiness_Category.GetCategoryIDByCategoryName(FilterItem));

            if (dtProducrFilter != null)
            {
                Image editImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-22 at 11.16.21 PM.jpeg");
                Image deleteImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-22 at 11.16.21 PM (2).jpeg");
                Image detailsImg = Image.FromFile(@"D:\WhatsApp Image 2026-06-22 at 11.16.21 PM (1).jpeg");

                flowLayoutPanel1.Controls.Clear();

                foreach (DataRow row in dtProducrFilter.Rows)
                {
                    Panel line = new Panel();
                    line.Width = flowLayoutPanel1.Width - 25;
                    line.Height = 80;
                    line.Margin = new Padding(0, 0, 0, 5);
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
                    lblName.Top = 22;
                    lblName.Width = 150;
                    lblName.Height = 35;
                    lblName.ForeColor = Color.White;
                    lblName.Font = new Font("Arial", 18, FontStyle.Bold);

                    Label lblPrice = new Label();
                    lblPrice.Text = row["Price"].ToString();
                    lblPrice.Left = 430;
                    lblPrice.Top = 22;
                    lblPrice.Width = 80;
                    lblPrice.Height = 35;
                    lblPrice.ForeColor = Color.White;
                    lblPrice.Font = new Font("Arial", 18, FontStyle.Bold);

                    Label lblStock = new Label();
                    lblStock.Text = row["Stock"].ToString();
                    lblStock.Left = 660;
                    lblStock.Top = 22;
                    lblStock.Width = 80;
                    lblStock.Height = 35;
                    lblStock.ForeColor = Color.White;
                    lblStock.Font = new Font("Arial", 18, FontStyle.Bold);

                    Label lblSold = new Label();
                    lblSold.Text = row["Sold"].ToString();
                    lblSold.Left = 880;
                    lblSold.Top = 22;
                    lblSold.Width = 80;
                    lblSold.Height = 35;
                    lblSold.ForeColor = Color.White;
                    lblSold.Font = new Font("Arial", 18, FontStyle.Bold);


                    Button btnEdit = new Button();
                    btnEdit.Left = 1000;
                    btnEdit.Top = 20;
                    btnEdit.Width = 60;
                    btnEdit.Height = 40;
                    btnEdit.Text = "";
                    btnEdit.BackColor = Color.Transparent;
                    btnEdit.ForeColor = Color.White;
                    btnEdit.FlatAppearance.BorderSize = 0;
                    btnEdit.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnEdit.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnEdit.FlatStyle = FlatStyle.Flat;
                    btnEdit.BackgroundImage = editImg;
                    btnEdit.BackgroundImageLayout = ImageLayout.Zoom;

                    Button btnDelete = new Button();
                    btnDelete.Left = 1095;
                    btnDelete.Top = 20;
                    btnDelete.Width = 60;
                    btnDelete.Height = 40;
                    btnDelete.Text = "";
                    btnDelete.BackColor = Color.Transparent;
                    btnDelete.ForeColor = Color.White;
                    btnDelete.FlatAppearance.BorderSize = 0;
                    btnDelete.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    btnDelete.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btnDelete.FlatStyle = FlatStyle.Flat;
                    btnDelete.BackgroundImage = deleteImg;
                    btnDelete.BackgroundImageLayout = ImageLayout.Zoom;

                    Button btnDetails = new Button();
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

                    btnEdit.Tag = row["ProductID"];
                    btnDelete.Tag = row["ProductID"];
                    btnDetails.Tag = row["ProductID"];

                    btnEdit.Click += btnEdit_Click;
                    btnDelete.Click += btnDelete_Click;
                    btnDetails.Click += btnDetails_Click;

                    line.Controls.Add(pic);
                    line.Controls.Add(lblName);
                    line.Controls.Add(lblPrice);
                    line.Controls.Add(lblStock);
                    line.Controls.Add(lblSold);
                    line.Controls.Add(btnEdit);
                    line.Controls.Add(btnDelete);
                    line.Controls.Add(btnDetails);

                    flowLayoutPanel1.Controls.Add(line);
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            DataRow row = dtSeller.Rows[0];
            label2.Text = (string)row["FullName"];
            label3.Text = (string)row["FullName"];
            GetTotalReveune();
            contextMenuStrip1.ForeColor = Color.White;
            LoadData();
            GetTotalProducts();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int ProductID = Convert.ToInt32(btn.Tag);
            Edit_Product form = new Edit_Product(this, ProductID);
            form.ShowDialog();
            LoadData();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int ProductID = Convert.ToInt32(btn.Tag);
            if (MessageBox.Show("Are you sure about the deletion","",MessageBoxButtons.OKCancel,MessageBoxIcon.Question)==DialogResult.OK)
                clsBusiness_Product.DeleteProduct(ProductID);
            label_TotalProduct.Text = (Convert.ToInt32(label_TotalProduct.Text)-1).ToString();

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
        private void button_Filter_MouseEnter(object sender, EventArgs e)
        {
            button_Filter.FlatAppearance.BorderSize = 3;
        }

        private void button_Filter_MouseLeave(object sender, EventArgs e)
        {
            button_Filter.FlatAppearance.BorderSize = 0;
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new Form5(this);
            form.ShowDialog();
        }

        private void label_Filter_Click(object sender, EventArgs e)
        {

        }

        private void button_OrdersSold_MouseEnter(object sender, EventArgs e)
        {
            button_OrdersSold.FlatAppearance.BorderSize = 3;
        }

        private void button_OrdersSold_MouseLeave(object sender, EventArgs e)
        {
            button_OrdersSold.FlatAppearance.BorderSize = 0;
        }

        private void button_AddCoupon_Click(object sender, EventArgs e)
        {
            AddCoupon form = new AddCoupon(this);
            form.ShowDialog(this);
        }

        private void button_OrdersSold_Click(object sender, EventArgs e)
        {
            OrderSold form = new OrderSold(this);
            form.ShowDialog(this);
        }
    }
}
