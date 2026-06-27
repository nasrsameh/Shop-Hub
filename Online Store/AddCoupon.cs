using Online_StoreBus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store
{
    
    public partial class AddCoupon : Form
    {
        int SellerID = 0;
        public AddCoupon(Form_Seller form)
        {
            InitializeComponent();
            SellerID = form.SellerIDV;

        }

        private void AddCoupon_Load(object sender, EventArgs e)
        {
            monthCalendar1.MinDate = DateTime.Now;
        }

       

        private void textBox_Date_MouseClick(object sender, MouseEventArgs e)
        {
           
        }

        private void monthcalender_DateSelected(object sender, DateRangeEventArgs e)
        {
            textBox_Date.Text = e.Start.ToString("dd/MM/yyyy");
            monthCalendar1.Visible=false;
        }

        private void button_AddCoupon_MouseEnter(object sender, EventArgs e)
        {
            button_AddCoupon.FlatAppearance.BorderSize = 5;
            
        }

        private void button_AddCoupon_MouseLeave(object sender, EventArgs e)
        {
            button_AddCoupon.FlatAppearance.BorderSize = 0;
        }

        private void button_AddCoupon_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textBox_Date.Text)||
                string.IsNullOrWhiteSpace(textBox_Code.Text)
                ||string.IsNullOrWhiteSpace(textBox_Discount.Text))
                MessageBox.Show("Complate Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!decimal.TryParse(textBox_Discount.Text,out decimal numD))
                MessageBox.Show("Enter Numbers in the Discount, not letters", "not letters", MessageBoxButtons.OK);
            else if (clsBusiness_Coupon.AddNewCoupon(textBox_Code.Text,numD, monthCalendar1.SelectionStart,SellerID))
                
                MessageBox.Show("Successfully Added", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("The Addition Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible == true)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void textBox_Discount_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Discount_ML(object sender, EventArgs e)
        {
          
            if (!int.TryParse(textBox_Discount.Text, out int discount) || discount < 0 || discount > 100)
            {
                textBox_Discount.Text = "0";
            }
        }
    
    }
}
