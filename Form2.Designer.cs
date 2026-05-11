namespace Night_form_project_
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            btnSideAlerts = new Button();
            dataGridView1 = new DataGridView();
            lblTotal = new Label();
            lblCritical = new Label();
            lblWarning = new Label();
            btnCritical = new Button();
            btnWarning = new Button();
            btnAll = new Button();
            txtSearch = new TextBox();
            label1 = new Label();
            btnPie = new Button();
            btnBar = new Button();
            txtChatHistory = new TextBox();
            txtAI = new TextBox();
            btnSend = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel1 = new Panel();
            label5 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            label3 = new Label();
            panelSidebar = new Panel();
            btnComplaints = new Button();
            panel6 = new Panel();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            btnSideLogout = new Button();
            btnSideSettings = new Button();
            btnSideMessages = new Button();
            btnSideReports = new Button();
            btnSideDashboard = new Button();
            panel7 = new Panel();
            panel8 = new Panel();
            label6 = new Label();
            panel9 = new Panel();
            label7 = new Label();
            panel10 = new Panel();
            label8 = new Label();
            dataGridView2 = new DataGridView();
            dataGridView3 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panelSidebar.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // btnSideAlerts
            // 
            btnSideAlerts.Location = new Point(42, 258);
            btnSideAlerts.Name = "btnSideAlerts";
            btnSideAlerts.Size = new Size(203, 55);
            btnSideAlerts.TabIndex = 2;
            btnSideAlerts.Text = "Alerts";
            btnSideAlerts.UseVisualStyleBackColor = true;
            btnSideAlerts.Click += btnSideAlerts_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 37);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(685, 234);
            dataGridView1.TabIndex = 0;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(59, 10);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(83, 32);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Total:";
            // 
            // lblCritical
            // 
            lblCritical.AutoSize = true;
            lblCritical.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCritical.Location = new Point(41, 13);
            lblCritical.Name = "lblCritical";
            lblCritical.Size = new Size(114, 32);
            lblCritical.TabIndex = 2;
            lblCritical.Text = "Critical:";
            lblCritical.Click += lblCritical_Click;
            // 
            // lblWarning
            // 
            lblWarning.AutoSize = true;
            lblWarning.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWarning.Location = new Point(52, 12);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(129, 32);
            lblWarning.TabIndex = 3;
            lblWarning.Text = "Warning:";
            // 
            // btnCritical
            // 
            btnCritical.BackColor = Color.Red;
            btnCritical.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCritical.Location = new Point(80, 64);
            btnCritical.Name = "btnCritical";
            btnCritical.Size = new Size(159, 37);
            btnCritical.TabIndex = 4;
            btnCritical.Text = "Show Critical";
            btnCritical.UseVisualStyleBackColor = false;
            btnCritical.Click += btnCritical_Click;
            // 
            // btnWarning
            // 
            btnWarning.BackColor = Color.Yellow;
            btnWarning.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWarning.Location = new Point(80, 118);
            btnWarning.Name = "btnWarning";
            btnWarning.Size = new Size(159, 39);
            btnWarning.TabIndex = 5;
            btnWarning.Text = "Show Warning";
            btnWarning.UseVisualStyleBackColor = false;
            btnWarning.Click += btnWarning_Click_1;
            // 
            // btnAll
            // 
            btnAll.BackColor = Color.Blue;
            btnAll.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAll.Location = new Point(80, 182);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(159, 38);
            btnAll.TabIndex = 6;
            btnAll.Text = "Show All";
            btnAll.UseVisualStyleBackColor = false;
            btnAll.Click += btnAll_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(28, 106);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(183, 27);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(57, 19);
            label1.TabIndex = 8;
            label1.Text = "search";
            // 
            // btnPie
            // 
            btnPie.BackColor = Color.AliceBlue;
            btnPie.Location = new Point(1497, 45);
            btnPie.Name = "btnPie";
            btnPie.Size = new Size(182, 49);
            btnPie.TabIndex = 9;
            btnPie.Text = "Pie Chart";
            btnPie.UseVisualStyleBackColor = false;
            btnPie.Click += btnPie_Click;
            // 
            // btnBar
            // 
            btnBar.BackColor = Color.AliceBlue;
            btnBar.Location = new Point(1497, 116);
            btnBar.Name = "btnBar";
            btnBar.Size = new Size(182, 50);
            btnBar.TabIndex = 10;
            btnBar.Text = "Bar Chart";
            btnBar.UseVisualStyleBackColor = false;
            btnBar.Click += btnBar_Click;
            // 
            // txtChatHistory
            // 
            txtChatHistory.Location = new Point(98, 112);
            txtChatHistory.Multiline = true;
            txtChatHistory.Name = "txtChatHistory";
            txtChatHistory.ScrollBars = ScrollBars.Vertical;
            txtChatHistory.Size = new Size(386, 139);
            txtChatHistory.TabIndex = 11;
            // 
            // txtAI
            // 
            txtAI.Location = new Point(98, 56);
            txtAI.Multiline = true;
            txtAI.Name = "txtAI";
            txtAI.Size = new Size(213, 39);
            txtAI.TabIndex = 12;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.Azure;
            btnSend.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(339, 56);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(146, 39);
            btnSend.TabIndex = 13;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(636, 9);
            label2.Name = "label2";
            label2.Size = new Size(397, 32);
            label2.TabIndex = 14;
            label2.Text = "WECLOME TO ADMIN PAGE";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_student_center_30;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 30);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.icons8_error_30;
            pictureBox2.Location = new Point(3, 13);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 31);
            pictureBox2.TabIndex = 16;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(10, 13);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 29);
            pictureBox3.TabIndex = 17;
            pictureBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnCritical);
            panel1.Controls.Add(btnAll);
            panel1.Controls.Add(btnWarning);
            panel1.Location = new Point(1149, 189);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 236);
            panel1.TabIndex = 18;
            panel1.Paint += panel1_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(95, 15);
            label5.Name = "label5";
            label5.Size = new Size(120, 23);
            label5.TabIndex = 7;
            label5.Text = "Quick Filters";
            // 
            // panel2
            // 
            panel2.BackColor = Color.SkyBlue;
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(lblTotal);
            panel2.Location = new Point(336, 64);
            panel2.Name = "panel2";
            panel2.Size = new Size(254, 55);
            panel2.TabIndex = 19;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Coral;
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(lblCritical);
            panel3.Location = new Point(669, 64);
            panel3.Name = "panel3";
            panel3.Size = new Size(286, 55);
            panel3.TabIndex = 20;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LemonChiffon;
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(lblWarning);
            panel4.Location = new Point(1052, 64);
            panel4.Name = "panel4";
            panel4.Size = new Size(298, 55);
            panel4.TabIndex = 21;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.Control;
            panel5.Controls.Add(label3);
            panel5.Controls.Add(dataGridView1);
            panel5.Location = new Point(336, 167);
            panel5.Name = "panel5";
            panel5.Size = new Size(709, 308);
            panel5.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(36, 9);
            label3.Name = "label3";
            label3.Size = new Size(134, 25);
            label3.TabIndex = 1;
            label3.Text = "Student List";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = SystemColors.HighlightText;
            panelSidebar.Controls.Add(btnComplaints);
            panelSidebar.Controls.Add(panel6);
            panelSidebar.Controls.Add(btnSideLogout);
            panelSidebar.Controls.Add(btnSideSettings);
            panelSidebar.Controls.Add(btnSideMessages);
            panelSidebar.Controls.Add(btnSideReports);
            panelSidebar.Controls.Add(btnSideAlerts);
            panelSidebar.Controls.Add(btnSideDashboard);
            panelSidebar.Location = new Point(12, 4);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(306, 1036);
            panelSidebar.TabIndex = 23;
            // 
            // btnComplaints
            // 
            btnComplaints.Location = new Point(52, 668);
            btnComplaints.Name = "btnComplaints";
            btnComplaints.Size = new Size(203, 51);
            btnComplaints.TabIndex = 8;
            btnComplaints.Text = "Show Complaints";
            btnComplaints.UseVisualStyleBackColor = true;
            btnComplaints.Click += btnComplaints_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.LemonChiffon;
            panel6.Controls.Add(pictureBox4);
            panel6.Controls.Add(label4);
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(306, 73);
            panel6.TabIndex = 7;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.icons8_administrator_30;
            pictureBox4.Location = new Point(16, 28);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(26, 27);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(65, 30);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 0;
            label4.Text = "Admin Panel";
            label4.Click += label4_Click;
            // 
            // btnSideLogout
            // 
            btnSideLogout.BackColor = Color.White;
            btnSideLogout.ForeColor = SystemColors.ActiveCaptionText;
            btnSideLogout.Location = new Point(52, 936);
            btnSideLogout.Name = "btnSideLogout";
            btnSideLogout.Size = new Size(203, 52);
            btnSideLogout.TabIndex = 6;
            btnSideLogout.Text = "Logout";
            btnSideLogout.UseVisualStyleBackColor = false;
            btnSideLogout.Click += btnSideLogout_Click;
            // 
            // btnSideSettings
            // 
            btnSideSettings.Location = new Point(52, 805);
            btnSideSettings.Name = "btnSideSettings";
            btnSideSettings.Size = new Size(203, 56);
            btnSideSettings.TabIndex = 5;
            btnSideSettings.Text = "Settings";
            btnSideSettings.UseVisualStyleBackColor = true;
            btnSideSettings.Click += btnSideSettings_Click;
            // 
            // btnSideMessages
            // 
            btnSideMessages.Location = new Point(42, 522);
            btnSideMessages.Name = "btnSideMessages";
            btnSideMessages.Size = new Size(203, 54);
            btnSideMessages.TabIndex = 4;
            btnSideMessages.Text = " Messages";
            btnSideMessages.UseVisualStyleBackColor = true;
            btnSideMessages.Click += btnSideMessages_Click;
            // 
            // btnSideReports
            // 
            btnSideReports.Location = new Point(42, 395);
            btnSideReports.Name = "btnSideReports";
            btnSideReports.Size = new Size(203, 52);
            btnSideReports.TabIndex = 3;
            btnSideReports.Text = " Student who filled night forms";
            btnSideReports.UseVisualStyleBackColor = true;
            btnSideReports.Click += btnSideReports_Click;
            // 
            // btnSideDashboard
            // 
            btnSideDashboard.Location = new Point(42, 112);
            btnSideDashboard.Name = "btnSideDashboard";
            btnSideDashboard.Size = new Size(203, 55);
            btnSideDashboard.TabIndex = 1;
            btnSideDashboard.Text = "Dashboard";
            btnSideDashboard.UseVisualStyleBackColor = true;
            btnSideDashboard.Click += btnSideDashboard_Click;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlLightLight;
            panel7.Controls.Add(panel8);
            panel7.Controls.Add(label6);
            panel7.Controls.Add(txtSearch);
            panel7.Location = new Point(1483, 189);
            panel7.Name = "panel7";
            panel7.Size = new Size(250, 236);
            panel7.TabIndex = 24;
            // 
            // panel8
            // 
            panel8.BackColor = Color.Azure;
            panel8.Controls.Add(label1);
            panel8.Location = new Point(25, 62);
            panel8.Name = "panel8";
            panel8.Size = new Size(169, 26);
            panel8.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(48, 16);
            label6.Name = "label6";
            label6.Size = new Size(124, 19);
            label6.TabIndex = 0;
            label6.Text = "Filter By Name";
            label6.Click += label6_Click;
            // 
            // panel9
            // 
            panel9.BackColor = SystemColors.ControlDark;
            panel9.Controls.Add(label7);
            panel9.Controls.Add(txtChatHistory);
            panel9.Controls.Add(txtAI);
            panel9.Controls.Add(btnSend);
            panel9.Location = new Point(1156, 459);
            panel9.Name = "panel9";
            panel9.Size = new Size(573, 277);
            panel9.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(98, 21);
            label7.Name = "label7";
            label7.Size = new Size(110, 19);
            label7.TabIndex = 12;
            label7.Text = "AI CHATBOT";
            // 
            // panel10
            // 
            panel10.Controls.Add(label8);
            panel10.Controls.Add(dataGridView2);
            panel10.Location = new Point(336, 774);
            panel10.Name = "panel10";
            panel10.Size = new Size(653, 266);
            panel10.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(23, 9);
            label8.Name = "label8";
            label8.Size = new Size(135, 23);
            label8.TabIndex = 1;
            label8.Text = "Night Form list";
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = SystemColors.Control;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(23, 35);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(611, 193);
            dataGridView2.TabIndex = 0;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(1156, 766);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(577, 274);
            dataGridView3.TabIndex = 27;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(1762, 1055);
            Controls.Add(dataGridView3);
            Controls.Add(panel10);
            Controls.Add(panel9);
            Controls.Add(panel7);
            Controls.Add(panelSidebar);
            Controls.Add(btnBar);
            Controls.Add(btnPie);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panelSidebar.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lblTotal;
        private Label lblCritical;
        private Label lblWarning;
        private Button btnCritical;
        private Button btnWarning;
        private Button btnAll;
        private TextBox txtSearch;
        private Label label1;
        private Button btnPie;
        private Button btnBar;
        private TextBox txtChatHistory;
        private TextBox txtAI;
        private Button btnSend;
        private Label label2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Label label3;
        private Panel panelSidebar;
        private Button btnSideDashboard;
        private Label label4;
        private Button btnSideSettings;
        private Button btnSideMessages;
        private Button btnSideReports;
        private Button btnSideLogout;
        private Button btnSideAlerts;
        private Panel panel6;
        private Label label5;
        private PictureBox pictureBox4;
        private Panel panel7;
        private Label label6;
        private Panel panel8;
        private Panel panel9;
        private Label label7;
        private Panel panel10;
        private DataGridView dataGridView2;
        private Label label8;
        private Button btnComplaints;
        private DataGridView dataGridView3;
    }
}