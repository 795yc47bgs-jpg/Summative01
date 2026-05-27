using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SectionC1._1
{
    public class MobilePhone
    {
        public string MobileCode { get; set; }
        public string Make { get; set; }
        public int Quantity { get; set; }
    }
    public partial class Form1 : Form
    {
        List<MobilePhone> mobilePhones = new List<MobilePhone>();
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                if (!int.TryParse(txtQuantity.Text, out int quantity))
                {
                    MessageBox.Show("Please enter a valid integer for Quantity.", "Invalid input",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                var phone = new MobilePhone
                {
                    MobileCode = txtCode.Text,
                    Make = txtMake.Text,
                    Quantity = quantity
                };
                
                mobilePhones.Add(phone);
                lblOutput.Text = "Record Added";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //delete a record based on MobileCode
            string code = txtCode.Text;
            var phone = mobilePhones.FirstOrDefault(p => p.MobileCode == code);
            if (phone != null)
            {
                mobilePhones.Remove(phone);
                lblOutput.Text = "Record Deleted";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text; //find a record based on MobileCode
            var phone = mobilePhones.FirstOrDefault(p => p.MobileCode == code);
            if (phone != null)
            {
                lblOutput.Text = "Record Found";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMake_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
