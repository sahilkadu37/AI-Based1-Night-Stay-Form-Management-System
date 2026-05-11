using ClosedXML.Excel;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.SqlClient;
using System.Drawing.Drawing2D;

namespace Night_form_project_
{
    public partial class Form2 : Form
    {
        DataTable dt = new DataTable();
        Chart chart1 = new Chart();

        string connectionString = @"Server=(localdb)\ProjectModels;Database=Nightstayform;Trusted_Connection=True;";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ApplyModernUI();
            SetupChart();
            ImportExcelToDatabase();
            LoadDatabaseData();

            // Sidebar default button
            ActivateButton(btnSideDashboard);

            // Hide AI initially
            txtChatHistory.Visible = false;
            txtAI.Visible = false;
            btnSend.Visible = false;
        }


        private void RoundPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();

            path.AddArc(
                new Rectangle(0, 0, radius, radius),
                180,
                90);

            path.AddArc(
                new Rectangle(panel.Width - radius, 0, radius, radius),
                270,
                90);

            path.AddArc(
                new Rectangle(panel.Width - radius,
                panel.Height - radius,
                radius,
                radius),
                0,
                90);

            path.AddArc(
                new Rectangle(0,
                panel.Height - radius,
                radius,
                radius),
                90,
                90);

            path.CloseFigure();

            panel.Region = new Region(path);
        }

        private void RoundButton(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();

            path.AddArc(
                new Rectangle(0, 0, radius, radius),
                180,
                90);

            path.AddArc(
                new Rectangle(btn.Width - radius, 0, radius, radius),
                270,
                90);

            path.AddArc(
                new Rectangle(btn.Width - radius,
                btn.Height - radius,
                radius,
                radius),
                0,
                90);

            path.AddArc(
                new Rectangle(0,
                btn.Height - radius,
                radius,
                radius),
                90,
                90);

            path.CloseFigure();

            btn.Region = new Region(path);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
        }

        private void RoundTextBox(Control txt, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();

            path.AddArc(
                new Rectangle(0, 0, radius, radius),
                180,
                90);

            path.AddArc(
                new Rectangle(txt.Width - radius, 0, radius, radius),
                270,
                90);

            path.AddArc(
                new Rectangle(txt.Width - radius,
                txt.Height - radius,
                radius,
                radius),
                0,
                90);

            path.AddArc(
                new Rectangle(0,
                txt.Height - radius,
                radius,
                radius),
                90,
                90);

            path.CloseFigure();

            txt.Region = new Region(path);
        }

        private void StyleDataGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.RoyalBlue;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgv.BackgroundColor = Color.White;

            dgv.RowTemplate.Height = 35;

            dgv.GridColor = Color.LightGray;
        }

        private void ApplyModernUI()
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ROUND PANELS
            RoundPanel(panel1, 25);
            RoundPanel(panel2, 25);
            RoundPanel(panel3, 25);
            RoundPanel(panel4, 25);
            RoundPanel(panel5, 25);

            // ROUND BUTTONS
            RoundButton(btnCritical, 20);
            RoundButton(btnWarning, 20);
            RoundButton(btnAll, 20);

            RoundButton(btnPie, 20);
            RoundButton(btnBar, 20);

            RoundButton(btnSend, 20);

            RoundButton(btnSideDashboard, 20);
            RoundButton(btnSideAlerts, 20);
            RoundButton(btnSideReports, 20);
            RoundButton(btnSideMessages, 20);
            RoundButton(btnSideSettings, 20);
            RoundButton(btnSideLogout, 20);

            // ROUND TEXTBOXES
            RoundTextBox(txtSearch, 15);
            RoundTextBox(txtAI, 15);

            // GRID STYLE
            StyleDataGrid(dataGridView1);
            StyleDataGrid(dataGridView2);
            StyleDataGrid(dataGridView3);

            // PANEL COLORS
            panel1.BackColor = Color.White;
            panel2.BackColor = Color.White;
            panel3.BackColor = Color.White;
            panel4.BackColor = Color.White;
            panel5.BackColor = Color.White;

            // SIDEBAR
            panelSidebar.BackColor = Color.FromArgb(25, 35, 50);

            // LABELS
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblCritical.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblWarning.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            // CHART
            chart1.BackColor = Color.White;
        }
        private void SetupChart()
        {
            chart1.Size = new Size(500, 250);

            // ✅ POSITION UNDER DATAGRID
            chart1.Location = new Point(320, 540);

            chart1.BackColor = Color.WhiteSmoke;

            chart1.BorderlineColor = Color.LightGray;
            chart1.BorderlineDashStyle = ChartDashStyle.Solid;
            chart1.BorderlineWidth = 1;

            chart1.ChartAreas.Clear();

            ChartArea area = new ChartArea();

            area.AxisX.Title = "Category";
            area.AxisY.Title = "Count";

            chart1.ChartAreas.Add(area);

            // ✅ IMPORTANT
            chart1.BringToFront();

            // Add only once
            if (!this.Controls.Contains(chart1))
            {
                this.Controls.Add(chart1);
            }
        }
        private void ImportExcelToDatabase()
        {
            string path = @"C:\Users\hp\Downloads\result1.xlsx";

            if (!File.Exists(path))
            {
                MessageBox.Show("Excel file not found!");
                return;
            }

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var workbook = new XLWorkbook(stream))
            {
                var worksheet = workbook.Worksheet(1);
                bool firstRow = true;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    new SqlCommand("DELETE FROM Students", con).ExecuteNonQuery();

                    foreach (var row in worksheet.RowsUsed())
                    {
                        if (firstRow)
                        {
                            firstRow = false;
                            continue;
                        }

                        string name = row.Cell(1).GetString();
                        string action = row.Cell(2).GetString();
                        string status = row.Cell(3).GetString();

                        SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Students (Name, Action, Status) VALUES (@name, @action, @status)", con);

                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@status", status);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void LoadDatabaseData()
        {
            dt.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);

                da.Fill(dt);
            }

            dataGridView1.DataSource = dt;

            UpdateDashboard();
            HighlightRows();
            LoadBarChart(dt);
        }

        private void UpdateDashboard()
        {
            int total = dt.Rows.Count;
            int critical = 0;
            int warning = 0;

            foreach (DataRow row in dt.Rows)
            {
                string action = row["Action"]?.ToString() ?? "";

                if (action == "Critical")
                    critical++;

                else if (action == "Warning")
                    warning++;
            }

            lblTotal.Text = "Total: " + total;
            lblCritical.Text = "Critical: " + critical;
            lblWarning.Text = "Warning: " + warning;

            lblCritical.ForeColor = Color.Red;
            lblWarning.ForeColor = Color.Orange;
        }

        private void HighlightRows()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Action"].Value == null)
                    continue;

                string action = row.Cells["Action"].Value.ToString();

                if (action == "Critical")
                    row.DefaultCellStyle.BackColor = Color.LightCoral;

                else if (action == "Warning")
                    row.DefaultCellStyle.BackColor = Color.Khaki;
            }
        }

        private void LoadBarChart(DataTable source)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            chart1.Titles.Add("Status Analysis");

            ChartArea area = new ChartArea();
            chart1.ChartAreas.Add(area);

            Series s = new Series();
            s.ChartType = SeriesChartType.Column;

            int critical = 0;
            int warning = 0;

            foreach (DataRow row in source.Rows)
            {
                string action = row["Action"]?.ToString() ?? "";

                if (action == "Critical")
                    critical++;

                else if (action == "Warning")
                    warning++;
            }

            if (critical == 0 && warning == 0)
                return;

            s.Points.AddXY("Critical", critical);
            s.Points.AddXY("Warning", warning);

            s.Points[0].Color = Color.Red;

            if (s.Points.Count > 1)
                s.Points[1].Color = Color.Orange;

            chart1.Series.Add(s);
        }

        private void LoadPieChart(DataTable source)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            chart1.Titles.Add("Status Distribution");

            ChartArea area = new ChartArea();
            chart1.ChartAreas.Add(area);

            Series s = new Series();
            s.ChartType = SeriesChartType.Pie;

            int critical = 0;
            int warning = 0;

            foreach (DataRow row in source.Rows)
            {
                string action = row["Action"]?.ToString() ?? "";

                if (action == "Critical")
                    critical++;

                else if (action == "Warning")
                    warning++;
            }

            if (critical == 0 && warning == 0)
                return;

            s.Points.AddXY("Critical", critical);
            s.Points.AddXY("Warning", warning);

            chart1.Series.Add(s);
        }

        // SIDEBAR BUTTON STYLE
        private void ResetSidebarButtons()
        {
            btnSideDashboard.BackColor = Color.WhiteSmoke;
            btnSideAlerts.BackColor = Color.WhiteSmoke;
            btnSideReports.BackColor = Color.WhiteSmoke;
            btnSideMessages.BackColor = Color.WhiteSmoke;
            btnSideSettings.BackColor = Color.WhiteSmoke;

            btnSideDashboard.ForeColor = Color.SaddleBrown;
            btnSideAlerts.ForeColor = Color.SaddleBrown;
            btnSideReports.ForeColor = Color.SaddleBrown;
            btnSideMessages.ForeColor = Color.SaddleBrown;
            btnSideSettings.ForeColor = Color.SaddleBrown;
        }

        private void ActivateButton(Button btn)
        {
            ResetSidebarButtons();

            btn.BackColor = Color.RoyalBlue;
            btn.ForeColor = Color.White;
        }

        // SEARCH
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = dt;
                HighlightRows();
                LoadBarChart(dt);
                return;
            }

            DataView dv = new DataView(dt);

            dv.RowFilter = $"Name LIKE '%{keyword}%' OR Action LIKE '%{keyword}%'";

            dataGridView1.DataSource = dv;

            HighlightRows();
            LoadBarChart(dv.ToTable());
        }

        // PIE CHART
        private void btnPie_Click(object sender, EventArgs e)
        {
            LoadPieChart(dt);
        }

        // BAR CHART
        private void btnBar_Click(object sender, EventArgs e)
        {
            LoadBarChart(dt);
        }

        // DASHBOARD BUTTON
        private void btnSideDashboard_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSideDashboard);

            dataGridView1.DataSource = dt;

            HighlightRows();
            LoadBarChart(dt);

            chart1.Visible = true;

            txtChatHistory.Visible = false;
            txtAI.Visible = false;
            btnSend.Visible = false;
        }

        // ALERTS BUTTON
        private void btnSideAlerts_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSideAlerts);

            DataView dv = new DataView(dt);

            dv.RowFilter = "Action = 'Critical'";

            dataGridView1.DataSource = dv;

            HighlightRows();
            LoadBarChart(dv.ToTable());

            chart1.Visible = true;
        }

        // REPORTS BUTTON
        private void btnSideReports_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSideReports);

            string path = @"C:\Users\hp\Downloads\Nightform.xlsx";

            DataTable reportTable = new DataTable();

            reportTable.Columns.Add("Name");
            reportTable.Columns.Add("Date");
            reportTable.Columns.Add("Email");

            // DATE TO MATCH
            DateTime todayDate = new DateTime(2026, 5, 9);

            using (var workbook = new XLWorkbook(path))
            {
                var worksheet = workbook.Worksheet(1);

                bool firstRow = true;

                foreach (var row in worksheet.RowsUsed())
                {
                    if (firstRow)
                    {
                        firstRow = false;
                        continue;
                    }

                    string name = row.Cell(1).GetString();

                    DateTime excelDate =
                        row.Cell(2).GetDateTime();

                    string email = row.Cell(3).GetString();

                    // MATCH DATE
                    if (excelDate.Date == todayDate.Date)
                    {
                        reportTable.Rows.Add(
                            name,
                            excelDate.ToString("dd-MM-yyyy"),
                            email
                        );
                    }
                }
            }

            dataGridView2.DataSource = reportTable;

            MessageBox.Show("Today's Night Form Report Loaded!");
        }

        // MESSAGES BUTTON
        private void btnSideMessages_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSideMessages);

            txtChatHistory.Visible = true;
            txtAI.Visible = true;
            btnSend.Visible = true;

            chart1.Visible = false;
        }

        // SETTINGS BUTTON
        private void btnSideSettings_Click(object sender, EventArgs e)
        {
            ActivateButton(btnSideSettings);

            Form4 settings = new Form4();

            settings.Show();
        }

        // LOGOUT BUTTON
        private void btnSideLogout_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form1 login = new Form1();
            login.Show();
        }

        // GROQ AI
        private async Task<string> AskGroq(string userInput)
        {
            string apiKey = "";

            string url = "https://api.groq.com/openai/v1/chat/completions";

            string data = GetDatabaseData();

            var requestBody = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                    new { role = "system", content = "You are an admin assistant." },
                    new { role = "user", content = $"Student Data:\n{data}\n\nQuestion: {userInput}" }
                }
            };

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                    var json = JsonConvert.SerializeObject(requestBody);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);

                    var responseString = await response.Content.ReadAsStringAsync();

                    dynamic result = JsonConvert.DeserializeObject(responseString);

                    if (result?.choices != null)
                    {
                        return result.choices[0].message.content.ToString();
                    }
                    else
                    {
                        return "AI Error:\n" + responseString;
                    }
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private string GetDatabaseData()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine($"{row["Name"]} - {row["Action"]} - {row["Status"]}");
            }

            return sb.ToString();
        }

        // SEND BUTTON
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string userInput = txtAI.Text.Trim();

            if (userInput == "")
                return;

            txtChatHistory.AppendText("You: " + userInput + Environment.NewLine);

            string reply = await AskGroq(userInput);

            txtChatHistory.AppendText("AI: " + reply + Environment.NewLine);

            txtAI.Clear();
        }

        private void lblCritical_Click(object sender, EventArgs e)
        {

        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCritical_Click(object sender, EventArgs e)
        {
            DataView dv = new DataView(dt);

            dv.RowFilter = "Action = 'Critical'";

            dataGridView1.DataSource = dv;

            HighlightRows();

            LoadBarChart(dv.ToTable());
        }

        private void btnWarning_Click_1(object sender, EventArgs e)
        {
            DataView dv = new DataView(dt);

            dv.RowFilter = "Action = 'Warning'";

            dataGridView1.DataSource = dv;

            HighlightRows();

            LoadBarChart(dv.ToTable());
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dt;

            HighlightRows();

            LoadBarChart(dt);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnComplaints_Click(object sender, EventArgs e)
        {
            DataTable complaintTable = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Complaints", con);

                da.Fill(complaintTable);
            }

            dataGridView3.DataSource = complaintTable;

            MessageBox.Show("Complaints Loaded!");
        }
    }
}