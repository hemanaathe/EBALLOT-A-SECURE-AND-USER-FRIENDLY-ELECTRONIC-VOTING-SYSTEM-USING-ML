using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Security_based_Voting_System
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ss s = new ss();
            s.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ss s = new ss();
            s.Show();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }
    }
}
