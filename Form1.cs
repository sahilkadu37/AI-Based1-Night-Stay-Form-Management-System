using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Night_form_project_
{
    public partial class Form1 : Form
    {
        string connectionString =
            @"Server=(localdb)\ProjectModels;Database=Nightstayform;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();

            // 🔒 Hide password initially
            textBox2.PasswordChar = '*';
        }

        // 🔐 LOGIN BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // ADMIN LOGIN
            if (username == "admin" && password == "123")
            {
                Form2 admin = new Form2();

                admin.Show();

                this.Hide();
                

                return;
            }

            // STUDENT LOGIN
            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                    "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    Form3 student = new Form3();

                    student.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username or password ❌");
                }
            }
        }

        // 📝 REGISTER BUTTON
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show(
                    "Enter username and password");

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                // CHECK USER
                string checkQuery =
                    "SELECT COUNT(*) FROM Users WHERE Username=@u";

                SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue("@u", username);

                int exists =
                    (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show(
                        "User already exists ⚠️");

                    return;
                }

                // INSERT USER
                string insertQuery =
                    "INSERT INTO Users (Username, Password) VALUES (@u, @p)";

                SqlCommand cmd =
                    new SqlCommand(insertQuery, con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Registered successfully ✅");
                textBox1.Clear();
                textBox2.Clear();

                
                textBox1.Focus();
            }
        }

        // 👁 SHOW / HIDE PASSWORD
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                textBox2.PasswordChar = '\0';
            }
            else
            {
                textBox2.PasswordChar = '*';
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}