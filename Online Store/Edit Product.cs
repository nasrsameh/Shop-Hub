using Online_StoreBus;
using Online_StoreData;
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
    public partial class Edit_Product : Form
    {
        int SellerID;
        int ProductID;
        DataTable dtproduct = new DataTable();
        public Edit_Product(Form_Seller form,int ProductID)
        {
            InitializeComponent();
            SellerID = form.SellerIDV;
            this.ProductID = ProductID;
            dtproduct = clsBusiness_Product.GetProduct(ProductID);
        
        }
        
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button_ChooseImage_MouseEnter(object sender, EventArgs e)
        {
            button_ChooseImage.FlatAppearance.BorderSize = 3;
        }

        private void button_ChooseImage_MouseLeave(object sender, EventArgs e)
        {
            button_ChooseImage.FlatAppearance.BorderSize = 0;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_EditProduct_MouseEnter(object sender, EventArgs e)
        {
            button_EditProduct.FlatAppearance.BorderSize = 3;
        }

        private void button_EditProduct_MouseLeave(object sender, EventArgs e)
        {
            button_EditProduct.FlatAppearance.BorderSize = 0;
        }
        int Sold = 0;
        private void button_EditProduct_Click(object sender, EventArgs e)
        {
           

        }
        private void LoadCategories()
        {
            SqlConnection con = new SqlConnection("Server=.;Database=OnlineStoreDB;Integrated Security=True;");

            string query = "SELECT CategoryID, CategoryName FROM Categories";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            comboBox_Category.DataSource = dt;

            comboBox_Category.DisplayMember = "CategoryName";
            comboBox_Category.ValueMember = "CategoryID";
        }
        string ImagePath;
        private void Edit_Product_Load(object sender, EventArgs e)
        {
            LoadCategories();
            DataRow[] row;
            row = dtproduct.Select("1=1");
            foreach (DataRow dr in row)
            {
                ImagePath = dr["ImagePath"].ToString();

                pictureBox1.Image = Image.FromFile(ImagePath);

                textBox_ProductName.Text = dr["ProductName"].ToString();
                textBox_Description.Text = dr["Description"].ToString();
                textBox_Price.Text = dr["Price"].ToString();
                textBox_Stock.Text = dr["Stock"].ToString();

                comboBox_Category.Text =clsBusiness_Category.GetCategoryNameByCategoryID(Convert.ToInt32(dr["CategoryID"]));
            }
        }
        
        private void button_EditProduct_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure about the Modification", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            { 

                if (string.IsNullOrWhiteSpace(textBox_ProductName.Text)
                   || string.IsNullOrWhiteSpace(textBox_Description.Text)
                   || string.IsNullOrWhiteSpace(textBox_Price.Text)
                   || string.IsNullOrWhiteSpace(textBox_Stock.Text)
                   || pictureBox1.Image == null)
                    MessageBox.Show("Complate Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (!(int.TryParse(textBox_Stock.Text, out int num) || decimal.TryParse(textBox_Price.Text, out decimal deNum)))
                    MessageBox.Show("Enter Numbers in the Stock (Quantity) and Price, not letters", "not letters", MessageBoxButtons.OK);
                else if (clsBusiness_Product.UpdateProduct(ProductID,textBox_ProductName.Text,textBox_Description.Text,decimal.Parse(textBox_Price.Text),
                    int.Parse(textBox_Stock.Text),ImagePath,clsDataAccessLayer_Category.GetCategoryIDByCategoryName(comboBox_Category.Text),SellerID,Sold))
                    
                    MessageBox.Show("Successfully Edited", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("The Editition Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void button_ChooseImage_Click(object sender, EventArgs e)
        {
            
            openFileDialog1.Filter = "Images|*.jpg;*.png;*.jpeg";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ImagePath = openFileDialog1.FileName;

                pictureBox1.Image = Image.FromFile(ImagePath);
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

