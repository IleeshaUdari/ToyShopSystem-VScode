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
    public partial class Salary_Component : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-RR83DSJ;Initial Catalog=toyshop;Integrated Security=True;Trust Server Certificate=True");
        string id = "";

        public Salary_Component()
        {
            InitializeComponent();
        }

        private void txt_Rate_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txt_salary_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txt_Allowance_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Mainmenu mm = new Mainmenu();
            mm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //search by nic
            txt_nic.Clear();
            txt_salary.Clear();
            txt_Rate.Clear();
            txt_Allowance.Clear(); 

            txt_Value.Clear();
            txt_Hours.Clear();
            txt_Tax_Rate.Clear();
            txt_Tax_Value.Clear();
            txt_No_Pay_Days.Clear();
            txt_No_Pay_Value.Clear();
            txt_Gross_Pay.Clear();
            txt_Base_Pay.Clear();

            //No pay Day Count
            txt_working_Days.Clear();
            Employee_worked_Days.Clear();
            txt_Leaves.Clear();

            // datetimepicker clear
            datetime_Start.Value = DateTime.Now;
            dateTime_End.Value = DateTime.Now;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txt_salary.Text, out decimal monthlySalary) &&
            decimal.TryParse(txt_Allowance.Text, out decimal allowances) &&
            decimal.TryParse(txt_Hours.Text, out decimal overtimeHourlyPay))
            {
                if (decimal.TryParse(txt_Hours.Text, out decimal overtimeHours))
                {
                    decimal basePayValue = monthlySalary + allowances + (overtimeHourlyPay * overtimeHours);
                    txt_Base_Pay.Text = basePayValue.ToString("N2");
                }
                else
                {
                    MessageBox.Show("Invalid number of overtime hours.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Invalid monthly salary, allowances, or overtime hourly pay rate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txt_Gross_Pay_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txt_No_Pay_Value_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txt_salary.Text, out decimal basicPay))
            {
                if (decimal.TryParse(txt_No_Pay_Days.Text, out decimal absentDays))
                {
                    int salaryCycleDateRange = 30;
                    decimal noPayValue = (basicPay / salaryCycleDateRange) * absentDays;
                    txt_No_Pay_Value.Text = noPayValue.ToString("N2");
                }
                else
                {
                    MessageBox.Show("Invalid number of absent days.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txt_Base_Pay_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txt_Base_Pay.Text, out decimal basePayValue) &&
           decimal.TryParse(txt_No_Pay_Value.Text, out decimal noPayValue))
            {
                decimal governmentTaxRate = 0.04m;
                decimal grossPay = basePayValue - (noPayValue + basePayValue * governmentTaxRate);
                txt_Gross_Pay.Text = grossPay.ToString("N2");
            }
            else
            {
                MessageBox.Show("Invalid Base Pay Value or No Pay Value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Salary_nic = txt_nic.Text;
            if (Salary_nic == "")
            {
                MessageBox.Show("Error: please fill NIC first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("select *from Salary_component where nic= '" + Salary_nic + "'");
                    SqlDataReader myR = cmd.ExecuteReader();
                    if (myR.HasRows)
                    {
                        while (myR.Read())
                        {
                            datetime_Start.Text = myR["datetimestart"].ToString();
                            dateTime_End.Text = myR["datetimeEnd"].ToString();
                            txt_nic.Text = myR["nic"].ToString();
                            txt_working_Days.Text = myR["workingdays"].ToString();
                            txt_Allowance.Text = myR["Allowance"].ToString();
                            txt_Rate.Text = myR["Rate"].ToString();
                            txt_salary.Text = myR["salary"].ToString();
                            txt_working_Days.Text = myR["workingdays"].ToString();
                            Employee_worked_Days.Text = myR["EmployeeworkedDays"].ToString();
                            txt_Leaves.Text = myR["leaves"].ToString();
                            txt_No_Pay_Days.Text = myR["nopaydays"].ToString();
                            txt_Hours.Text = myR["hours"].ToString();
                            txt_Tax_Rate.Text = myR["Tax"].ToString();
                            txt_Value.Text = myR.ToString();
                            txt_Base_Pay.Text = myR["Basepay"].ToString();
                            txt_Tax_Value.Text = myR["Taxvalue"].ToString();
                            txt_No_Pay_Value.Text = myR["Nopayvalue"].ToString();
                            txt_Gross_Pay.Text = myR[""].ToString();


                            button2.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sorry, No record from this nic..");
                    }
                    MessageBox.Show("Record added successfully");
                    con.Close();

                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
        }

        private void datetime_Start_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTime_End_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Salary_Component_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'toyshopDataSet4.SalaryTable' table. You can move, or remove it, as needed.
            this.salaryTableTableAdapter.Fill(this.toyshopDataSet4.SalaryTable);

        }
    }
}
