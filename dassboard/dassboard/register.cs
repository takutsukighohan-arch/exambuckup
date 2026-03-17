using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dassboard
{
    public partial class register : Form
    {
        public register()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void register_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new object[] { "CT-1A", "ACT-1B", "ACT-AC" });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text?.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age = 0;

            if (string.IsNullOrEmpty(firstname))
            {
                MessageBox.Show("Please enter firstname");


            }
            else if (string.IsNullOrEmpty(lastname))
            {
                MessageBox.Show("Please enter firstname");

            }
            else if (string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Please enter Course");

            }
            else if (string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please enter Section");

            }
            else if (!int.TryParse(txtAge.Text, out age)) 
            {
                MessageBox.Show("PLease enter valid age");
            
            }
            else
            {
                DBConnect db = new DBConnect();
                try
                {
                    db.Open();

                    string query = "INSERT INTO tudent_management (firstname, lastname, course, section, age )";
                    query += " VALUES (@firstname, @lastname, @course, @section, @age)";

                    MySql.Data.MySqlClient.MySqlCommand cmd =
                        new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection
                        );

                    cmd.Parameters.AddWithValue("@firstname", firstname);
                    cmd.Parameters.AddWithValue("@lastname", lastname);
                    cmd.Parameters.AddWithValue("@course", course);
                    cmd.Parameters.AddWithValue("@section", section);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Added Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally 
                {
                    db.Close();
                
                
                }
                
            }

        }
    }
}
