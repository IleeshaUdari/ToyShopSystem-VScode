using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Monthly_Salary_Report : Form
    {

        
      
        public Monthly_Salary_Report()
        {
            InitializeComponent();
        }

        private void txt_nic_TextChanged(object sender, EventArgs e)
        {

        }

        private void Monthly_Salary_Report_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'toyshopDataSet5.MonthlySalaryTable' table. You can move, or remove it, as needed.
            this.monthlySalaryTableTableAdapter.Fill(this.toyshopDataSet5.MonthlySalaryTable);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
