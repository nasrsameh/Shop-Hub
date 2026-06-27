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
    public partial class Use_Coupon : Form
    {
        public int ProductID = 0;
        public decimal discount = 0;
        public int BuyerID = 0;
        public Use_Coupon(Cart form,int ProductID)
        {
            InitializeComponent();
            this.ProductID = ProductID;
            this.BuyerID = form.BuyerID;
        }

        private void Mouse_Enter(object sender, EventArgs e)
        {
            button1.FlatAppearance.BorderSize = 3;
        }

        private void Mouse_Leave(object sender, EventArgs e)
        {
            button1.FlatAppearance.BorderSize = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dtCoupon = clsBusiness_Coupon.GetCoupon(clsBusiness_Seller.GetSellerIDByProductID(ProductID), textBox_Code.Text);
            if (dtCoupon != null)
            {
                
                if (dtCoupon.Rows.Count != 0)
                {
                    DataRow Row = dtCoupon.Rows[0];
                    discount = Convert.ToDecimal(Row["Discount"]);
                    Buy form = new Buy(this);
                    form.ShowDialog();
                }
                else
                    MessageBox.Show("Invalid coupon code");
            }
        }
    }
}
