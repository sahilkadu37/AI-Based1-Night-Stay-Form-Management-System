using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Night_form_project_
{
    public partial class Form3 : Form
    {
        string connectionString = @"Server=(localdb)\ProjectModels;Database=Nightstayform;Trusted_Connection=True;";
        DataTable dt = new DataTable();

        public Form3()
        {
            InitializeComponent();
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            // optional (leave empty or implement live search later)
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // optional
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearchName.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Enter name first");
                return;
            }

            dt.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Students WHERE Name = @name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            dataGridView1.DataSource = dt;

            // ✅ SHOW DATA IN LABELS
            if (dt.Rows.Count > 0)
            {
                lblName.Text = "Name: " + dt.Rows[0]["Name"].ToString();
                lblAction.Text = "Action: " + dt.Rows[0]["Action"].ToString();
                lblStatus.Text = "Status: " + dt.Rows[0]["Status"].ToString();

                // 🎨 COLOR BASED ON STATUS
                if (dt.Rows[0]["Action"].ToString() == "Critical")
                {
                    lblAction.ForeColor = Color.Red;
                }
                else
                {
                    lblAction.ForeColor = Color.Orange;
                }

                MessageBox.Show("Result found ✅");
            }
            else
            {
                MessageBox.Show("No result found ❌");

                // reset labels
                lblName.Text = "Name:";
                lblAction.Text = "Action:";
                lblStatus.Text = "Status:";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmitComplaint_Click(object sender, EventArgs e)
        {
            string name = txtComplaintName.Text.Trim();
            string regno = txtRegNo.Text.Trim();
            string complaint = rtbComplaint.Text.Trim();

            if (name == "" || regno == "" || complaint == "")
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "INSERT INTO Complaints (Name, RegNo, Complaint) VALUES (@n, @r, @c)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@r", regno);
                cmd.Parameters.AddWithValue("@c", complaint);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Complaint submitted successfully!");

                txtComplaintName.Clear();
                txtRegNo.Clear();
                rtbComplaint.Clear();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnStudentLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Student Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();

                login.Show();

                this.Close();
            }
        }
    }
}
