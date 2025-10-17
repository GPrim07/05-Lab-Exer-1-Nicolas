using System;
using System.IO;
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
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();


            cmbGender.Items.AddRange(new string[] { "Male", "Female" });
            cmbProgram.Items.AddRange(new string[] { "BS Information Technology", "BS Computer Science" });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studentNo = txtStudentNo.Text.Trim();
            if (string.IsNullOrEmpty(studentNo))
            {
                MessageBox.Show("Student Number is required to name the file.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentNo.Focus();
                return;
            }

            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string mi = txtMI.Text.Trim();
            string program = cmbProgram.Text;
            string gender = cmbGender.Text;
            string age = txtAge.Text.Trim();
            
            string birthday = dtpBirthday.Value.ToString("yyyy-MM-dd");
            string contactNo = txtContactNo.Text.Trim();

           
            string[] registrationData = new string[]
            {
                "Student No.:" + studentNo,
                "Full Name:" + lastName + ", " + firstName + ", " + mi + ".",
                "Program: " + program,
                "Gender: " + gender,
                "Age: " + age,
                "Birthday: " + birthday,
                "Contact No." + contactNo
            };

            
            string fileName = studentNo + ".txt";
            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string fullPath = Path.Combine(docPath, fileName);

            
            try
            {
                using (StreamWriter outputFile = new StreamWriter(fullPath))
                {
                   
                    foreach (string line in registrationData)
                    {
                        outputFile.WriteLine(line);
                        
                    }
                }

                MessageBox.Show($"Registration file '{fileName}' created successfully in:\n{docPath}", "Challenge Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while writing the file: " + ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
