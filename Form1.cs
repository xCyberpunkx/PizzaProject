using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PizzaProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void resetForm()
        {
            // group boxes
            gbCrust.Enabled = true;
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbWhere.Enabled = true;
            gbSummary.Enabled = true;
            // size
            rbSmall.Checked = true;
            // toppings 
            cbExtraCheese.Checked = false;
            cbTuna.Checked = false;
            cbMayo.Checked = false;
            cbHarissa.Checked = false;
            // in out 
            rbIn.Checked = true;
            // thin
            rbThin.Checked = true;
            
        }
        void UpdateOrder()
        {
            UpdateCrust();
            UpdateToppings();
            UpdateSize();
            UpdateTotalPrice();
           
        }
        void UpdateCrust() 
        {
            UpdateTotalPrice();
            if(rbThin.Checked)
            {
                lbCrustResult.Text = "Thin";
                return;
            }
            if(rbThick.Checked)
            {
                lbCrustResult.Text = "Thick";
                return;
            }
        }
     void   UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";
            if(cbExtraCheese.Checked)
            {
                sToppings += "Extra Cheese";
            }
             if (cbTuna.Checked)
            {
                sToppings += ", Tuna";
            }
             if(cbMayo.Checked)
            {
                sToppings += ", Mayonnaise";
            }
            if(cbHarissa.Checked)
            {
                sToppings += ", Harrisa";
            }
            if(sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1,sToppings.Length - 1).Trim();
            }
            if(sToppings == "")
            {
                sToppings = "No Toppings";
            }
            lbToppingsResult.Text = sToppings;
        }
      void  UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lbSizeResult.Text = "Small";
                return;
            }
             if (rbMedium.Checked)
            {
                lbSizeResult.Text = "Medium";
                return;
            }
             if (rbLarge.Checked)
            {
                lbSizeResult.Text = "Large";
                return;

            }
        }
        void UpdateTotalPrice()
        {
            lbPrice.Text = "$" + CalculateTotalPrice().ToString();

        }
        int CalculateTotalPrice()
        {
            return  GetSelectedSizePrices() +  CalculateToppingsPrices() +  GetSelectedCrustPrices();
        }
        int GetSelectedSizePrices()
        {
            if(rbSmall.Checked)
            {
                return Convert.ToInt32(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
                return Convert.ToInt32(rbMedium.Tag);
            }
            else 
            {
                return Convert.ToInt32(rbLarge.Tag);
            }
        }
       int GetSelectedCrustPrices()
        {
             if (rbThin.Checked)
            {
                return Convert.ToInt32(rbThin.Tag);
            }
            else
            {
                return Convert.ToInt32(rbThick.Tag);
            }
        }
       int CalculateToppingsPrices() 
        {
            int totalToppingsPrice = 0;
            if (cbExtraCheese.Checked)
                 totalToppingsPrice += Convert.ToInt32(cbExtraCheese.Tag);
            if (cbTuna.Checked)
                 totalToppingsPrice += Convert.ToInt32(cbTuna.Tag);
            return totalToppingsPrice;
        }
        private void lbWhereToEatResult_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm your order please!","Confirm",MessageBoxButtons.OKCancel,MessageBoxIcon.Information) == DialogResult.OK  )
            {
                MessageBox.Show("Order Placed secussfully", "Confirmed!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gbCrust.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbWhere.Enabled = false;
                gbSummary.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            resetForm();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void cbExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbTuna_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbMayo_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbHarissa_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrder();
        }

        private void rbIn_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatResult.Text = "In";
        }

        private void rbOut_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatResult.Text = "out";
        }
    }
}