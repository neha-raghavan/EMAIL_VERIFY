using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EMAIL_VERIFY
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string pattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
        private void txtName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                txtName.Focus();
                // MessageBox.Show("Please fill the name!!");
               // errorProvider1.Icon = Properties.Resources.err;
                errorProvider1.SetError(this.txtName, "Please fill the name!!");
            }
            else
            {
              //  errorProvider1.Icon = Properties.Resources.check;
                 errorProvider1.Clear();
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (Regex.IsMatch(txtEmail.Text, pattern)==false)
            {
                txtEmail.Focus();
                errorProvider2.SetError(this.txtEmail, "Email Invalid !!");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtName.Text))
            {
                txtName.Focus();
                // MessageBox.Show("Please fill the name!!");
                // errorProvider1.Icon = Properties.Resources.err;
                errorProvider1.SetError(this.txtName, "Please fill the name!!");
            }
            else if (Regex.IsMatch(txtEmail.Text,pattern) == false)
            {
                txtEmail.Focus();
                errorProvider2.SetError(this.txtEmail, "Email Invalid !!");
            }
            else
            {
                MessageBox.Show("Welcome !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            

        }
    }
}
