using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05_Lab_Exer_1_Nicolas
{
    public partial class FrmLab1 : Form
    {
        public FrmLab1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FrmFileName fileForm = new FrmFileName();
            fileForm.ShowDialog();

           
            if (string.IsNullOrEmpty(FrmFileName.SetFileName))
            {
                MessageBox.Show("File creation cancelled. No file name provided.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            
            string getInput = Text;

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string fullPath = Path.Combine(docPath, FrmFileName.SetFileName);

            try
            {
                
                using (StreamWriter outputFile = new StreamWriter(fullPath))
                {
                    outputFile.WriteLine(getInput);
                    Console.WriteLine(getInput);
                }

                MessageBox.Show($"Basic file '{FrmFileName.SetFileName}' created successfully in:\n{docPath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                FrmFileName.SetFileName = "";

               
                this.Hide();

                
                FrmRegistration regForm = new FrmRegistration();
                regForm.ShowDialog(); 
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while writing the file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



            }

        }
    }
}
