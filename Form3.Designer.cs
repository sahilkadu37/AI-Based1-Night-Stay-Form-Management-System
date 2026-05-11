namespace Night_form_project_
{
    partial class Form3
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
            txtSearchName = new TextBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            lblName = new Label();
            lblAction = new Label();
            lblStatus = new Label();
            panel1 = new Panel();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            label3 = new Label();
            panel4 = new Panel();
            label6 = new Label();
            label5 = new Label();
            lblComplaintName = new Label();
            btnSubmitComplaint = new Button();
            rtbComplaint = new RichTextBox();
            txtRegNo = new TextBox();
            txtComplaintName = new TextBox();
            label7 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(35, 100);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(470, 27);
            txtSearchName.TabIndex = 0;
            txtSearchName.TextChanged += txtSearchName_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Cyan;
            button1.Location = new Point(35, 205);
            button1.Name = "button1";
            button1.Size = new Size(212, 46);
            button1.TabIndex = 1;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnSearch_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(469, 255);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(85, 67);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 23);
            lblName.TabIndex = 3;
            lblName.Text = "Name";
            // 
            // lblAction
            // 
            lblAction.AutoSize = true;
            lblAction.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAction.Location = new Point(86, 189);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(58, 19);
            lblAction.TabIndex = 4;
            lblAction.Text = "Action";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(85, 133);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(54, 19);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSearchName);
            panel1.Controls.Add(button1);
            panel1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(12, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 365);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 59);
            label4.Name = "label4";
            label4.Size = new Size(236, 38);
            label4.TabIndex = 3;
            label4.Text = "Enter your name to search details\r\n\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(42, 25);
            label2.Name = "label2";
            label2.Size = new Size(205, 25);
            label2.TabIndex = 2;
            label2.Text = "Search Your Name ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(626, 9);
            label1.Name = "label1";
            label1.Size = new Size(341, 38);
            label1.TabIndex = 7;
            label1.Text = "Welcome to User Page";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Azure;
            panel2.Controls.Add(dataGridView1);
            panel2.Location = new Point(899, 69);
            panel2.Name = "panel2";
            panel2.Size = new Size(531, 299);
            panel2.TabIndex = 8;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Azure;
            panel3.Controls.Add(label3);
            panel3.Controls.Add(lblName);
            panel3.Controls.Add(lblAction);
            panel3.Controls.Add(lblStatus);
            panel3.Location = new Point(39, 481);
            panel3.Name = "panel3";
            panel3.Size = new Size(654, 238);
            panel3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(289, 17);
            label3.Name = "label3";
            label3.Size = new Size(57, 19);
            label3.TabIndex = 6;
            label3.Text = "Result";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Azure;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(lblComplaintName);
            panel4.Controls.Add(btnSubmitComplaint);
            panel4.Controls.Add(rtbComplaint);
            panel4.Controls.Add(txtRegNo);
            panel4.Controls.Add(txtComplaintName);
            panel4.Location = new Point(899, 455);
            panel4.Name = "panel4";
            panel4.Size = new Size(547, 301);
            panel4.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(81, 161);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 6;
            label6.Text = "Complaint";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 94);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 5;
            label5.Text = "Regno";
            label5.Click += label5_Click;
            // 
            // lblComplaintName
            // 
            lblComplaintName.AutoSize = true;
            lblComplaintName.Location = new Point(81, 30);
            lblComplaintName.Name = "lblComplaintName";
            lblComplaintName.Size = new Size(49, 20);
            lblComplaintName.TabIndex = 4;
            lblComplaintName.Text = "Name";
            // 
            // btnSubmitComplaint
            // 
            btnSubmitComplaint.BackColor = Color.Cyan;
            btnSubmitComplaint.Location = new Point(182, 229);
            btnSubmitComplaint.Name = "btnSubmitComplaint";
            btnSubmitComplaint.Size = new Size(176, 46);
            btnSubmitComplaint.TabIndex = 3;
            btnSubmitComplaint.Text = "Submit\r\n";
            btnSubmitComplaint.UseVisualStyleBackColor = false;
            btnSubmitComplaint.Click += btnSubmitComplaint_Click;
            // 
            // rtbComplaint
            // 
            rtbComplaint.Location = new Point(182, 121);
            rtbComplaint.Name = "rtbComplaint";
            rtbComplaint.Size = new Size(272, 85);
            rtbComplaint.TabIndex = 2;
            rtbComplaint.Text = "";
            // 
            // txtRegNo
            // 
            txtRegNo.Location = new Point(182, 72);
            txtRegNo.Name = "txtRegNo";
            txtRegNo.Size = new Size(125, 27);
            txtRegNo.TabIndex = 1;
            // 
            // txtComplaintName
            // 
            txtComplaintName.Location = new Point(182, 20);
            txtComplaintName.Name = "txtComplaintName";
            txtComplaintName.Size = new Size(125, 27);
            txtComplaintName.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(899, 411);
            label7.Name = "label7";
            label7.Size = new Size(202, 23);
            label7.TabIndex = 11;
            label7.Text = "Submit your Complaint\r\n";
            // 
            // button2
            // 
            button2.Location = new Point(39, 753);
            button2.Name = "button2";
            button2.Size = new Size(120, 29);
            button2.TabIndex = 12;
            button2.Text = "Logout";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnStudentLogout_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1583, 785);
            Controls.Add(button2);
            Controls.Add(label7);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearchName;
        private Button button1;
        private DataGridView dataGridView1;
        private Label lblName;
        private Label lblAction;
        private Label lblStatus;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private RichTextBox rtbComplaint;
        private TextBox txtRegNo;
        private TextBox txtComplaintName;
        private Label label6;
        private Label label5;
        private Label lblComplaintName;
        private Button btnSubmitComplaint;
        private Label label4;
        private Label label3;
        private Label label7;
        private Button button2;
    }
}