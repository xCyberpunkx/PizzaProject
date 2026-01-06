using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == txtUsername.Tag.ToString() && txtPassword.Text == txtPassword.Tag.ToString())
            {
                MessageBox.Show(
                    "Logged In Successfully!",
                    "OK!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
               
                Form frmForm1 = new Form1();
                frmForm1.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Username or password incorrect!",
                    "Error",
                    MessageBoxButtons.RetryCancel,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
