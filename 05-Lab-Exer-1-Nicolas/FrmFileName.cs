using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05_Lab_Exer_1_Nicolas
{
    public partial class FrmFileName : Form
    {
        public static string SetFileName = "";
        public FrmFileName()
        {
            InitializeComponent();
        }

        private void btnOkay_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                
                SetFileName = txtFileName.Text.Trim() + ".txt";

                
                this.Close();
            }
            else
            {
                MessageBox.Show("Please enter a file name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
