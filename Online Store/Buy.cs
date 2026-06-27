using Online_StoreBus;
using Online_StoreData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Online_Store
{
    public partial class Buy : Form
    {
        int ProductID;
        decimal Discount;
        int BuyerID;
        public Buy(Use_Coupon form)
        {
            InitializeComponent();
            this.ProductID = form.ProductID;
            Discount = form.discount;
            BuyerID = form.BuyerID;
        }

        private void button_Buy_ME(object sender, EventArgs e)
        {
            button_Buy.FlatAppearance.BorderSize = 3;
        }

        private void button_Buy_ML(object sender, EventArgs e)
        {
            button_Buy.FlatAppearance.BorderSize = 0;
        }

        private void button_Buy_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Successfully purchased", "", MessageBoxButtons.OK);
            clsBusiness_Order.AddNewOrder(BuyerID, DateTime.Now,ProductID,clsBusiness_Seller.GetSellerIDByProductID(ProductID));
            clsDataAccessLayer_Product.UpdateStockANdSold(Convert.ToInt32(textBox_Quantity.Text),ProductID);
        }

        private void Buy_Load(object sender, EventArgs e)
        {
            DataTable dataProduct = clsBusiness_Product.GetProduct(ProductID);
            DataRow row = dataProduct.Rows[0];
            textBox_ProductName.Text = (string)row["ProductName"];
            textBox_Price.Text = Convert.ToDecimal(row["Price"]).ToString("0.##");
            textBox_Discount.Text = Discount.ToString("0.##")+"%";
            textBox_Quantity.Text = "1";
            textBox_PriceAfter.Text = (Convert.ToDecimal(row["Price"]) * Discount/100).ToString("0.##");
           
            pictureBox1.Image = Image.FromFile((string)row["ImagePath"]);
           
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            textBox_Quantity.Text = (Convert.ToInt32(textBox_Quantity.Text) + 1).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(textBox_Quantity.Text)>1)
                textBox_Quantity.Text = (Convert.ToInt32(textBox_Quantity.Text) - 1).ToString();
        }
    }
}
