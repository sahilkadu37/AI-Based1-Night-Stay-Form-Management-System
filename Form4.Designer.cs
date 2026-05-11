namespace Night_form_project_
{
    partial class Form4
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
            chkDarkMode = new CheckBox();
            chkAI = new CheckBox();
            btnRefresh = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // chkDarkMode
            // 
            chkDarkMode.AutoSize = true;
            chkDarkMode.Location = new Point(39, 50);
            chkDarkMode.Name = "chkDarkMode";
            chkDarkMode.Size = new Size(154, 24);
            chkDarkMode.TabIndex = 0;
            chkDarkMode.Text = "Enable Dark Mode";
            chkDarkMode.UseVisualStyleBackColor = true;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
            // 
            // chkAI
            // 
            chkAI.AutoSize = true;
            chkAI.Location = new Point(39, 105);
            chkAI.Name = "chkAI";
            chkAI.Size = new Size(119, 24);
            chkAI.TabIndex = 1;
            chkAI.Text = "Show AI Chat";
            chkAI.UseVisualStyleBackColor = true;
            chkAI.CheckedChanged += chkAI_CheckedChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(39, 183);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(119, 29);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = " Refresh Data";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(39, 255);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(119, 29);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(1395, 545);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(chkAI);
            Controls.Add(chkDarkMode);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkDarkMode;
        private CheckBox chkAI;
        private Button btnRefresh;
        private Button btnClose;
    }
}