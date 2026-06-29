using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Mainmenu : Form
    {
        public Mainmenu()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Monthly_Salary_Report cus = new Monthly_Salary_Report();
            cus.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Setting_component cus = new Setting_component();
            cus.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerDetails cus = new CustomerDetails();
            cus.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employee_component cus = new Employee_component();
            cus.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Salary_Component cus = new Salary_Component();
            cus.Show();
            this.Hide();
        }
    }
}
