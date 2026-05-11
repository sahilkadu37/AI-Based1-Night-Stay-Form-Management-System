using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Night_form_project_
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

        }

        // 🌙 DARK MODE
        private void chkDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDarkMode.Checked)
            {
                this.BackColor = Color.FromArgb(40, 40, 40);

                chkDarkMode.ForeColor = Color.White;
                chkAI.ForeColor = Color.White;

                btnRefresh.BackColor = Color.DimGray;
                btnRefresh.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.WhiteSmoke;

                chkDarkMode.ForeColor = Color.Black;
                chkAI.ForeColor = Color.Black;

                btnRefresh.BackColor = SystemColors.Control;
                btnRefresh.ForeColor = Color.Black;
            }
        }

        // 🤖 SHOW AI CHAT
        private void chkAI_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAI.Checked)
            {
                MessageBox.Show("AI Chat Enabled");
            }
            else
            {
                MessageBox.Show("AI Chat Disabled");
            }
        }

        // 🔄 REFRESH DATA
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Refreshed Successfully!");
        }

        // ❌ CLOSE SETTINGS
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}    