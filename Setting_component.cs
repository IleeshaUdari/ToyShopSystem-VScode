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
    public partial class Setting_component : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-RR83DSJ;Initial Catalog=toyshop;Integrated Security=True;Trust Server Certificate=True");
        string id = "";


        public Setting_component()
        {
            InitializeComponent();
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
            // datetimepicker clear
            datetime_month_Start.Value = DateTime.Now;
            datetime_month_End.Value = DateTime.Now;

            txt_Tax_Rate.Clear();
            txt_Leaves.Clear();
            

            //Monthly Day Count
            txt_daycount.Clear();
            txt_holidays.Clear();
            txt_Working_Days.Clear();

        }

        private void datetime_month_Start_ValueChanged(object sender, EventArgs e)
        {
            string startDate = datetime_month_Start.Value.ToString("yyyy-MM-dd");
            string endDate = datetime_month_End.Value.ToString("yyyy-MM-dd");

            double numberofdays = (datetime_month_End.Value- datetime_month_Start.Value).TotalDays + 1;
            txt_daycount.Text = ""+ numberofdays;
        }

        private void datetime_month_End_ValueChanged(object sender, EventArgs e)
        {
            double numberofdays = (datetime_month_End.Value - datetime_month_Start.Value).TotalDays + 1;
            txt_daycount.Text = "" + numberofdays;
        }

        private void txt_holidays_TextChanged(object sender, EventArgs e)
        {
            int dayCount = Int32.Parse(txt_daycount.Text);
            //double dayCount = Double.parse(txt_daycount.text);
            int holidays = Int32.Parse(txt_holidays.Text);
            int workingDays = dayCount - holidays;
            txt_Working_Days.Text = "" + workingDays;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string sdm_start = datetime_month_Start.Text;
            string sdm_End=datetime_month_End.Text;
            string Day_count=txt_daycount.Text;
            string Holidays=txt_holidays.Text;
            string working_days=txt_Working_Days.Text;
            string Tax_Rate=txt_Tax_Rate.Text;
            string Employee_leaves_for_the_year=txt_Leaves.Text;

           

            if (sdm_start == "" || sdm_End == "" || Day_count == ""
                || Holidays == "" || working_days == "" || Tax_Rate == "" ||
                Employee_leaves_for_the_year == "")
            {
                MessageBox.Show("Error : Fill all feilds first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Update Setting_component SET start_date = '" + sdm_start + "', start_end = '" + sdm_End + "',Day count = '" + Day_count + "', Holidays= '" + Holidays + "',Working_days = '" + working_days + "', Tax_Rate = '" + Tax_Rate + "', Employee_leaves = '" + Employee_leaves_for_the_year + "' ", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();

                   // this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);
                   // clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string Employee_leaves_for_the_year = txt_Leaves.Text;
            if (Employee_leaves_for_the_year != "")
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();

                    //this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);
                   // clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Error:Please fill leaves first");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sdm_start = datetime_month_Start.Text;
            string sdm_End = datetime_month_End.Text;
            string Day_count = txt_daycount.Text;
            string Holidays = txt_holidays.Text;
            string working_days = txt_Working_Days.Text;
            string Tax_Rate = txt_Tax_Rate.Text;
            string Employee_leaves_for_the_year = txt_Leaves.Text;



            if (sdm_start == "" || sdm_End == "" || Day_count == ""
                || Holidays == "" || working_days == "" || Tax_Rate == "" ||
                Employee_leaves_for_the_year == "")
            {
                MessageBox.Show("Error : Fill all feilds first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("insert into Setting_component SET start_date = '" + sdm_start + "', start_end = '" + sdm_End + "',Day count = '" + Day_count + "', Holidays= '" + Holidays + "',Working_days = '" + working_days + "', Tax_Rate = '" + Tax_Rate + "', Employee_leaves = '" + Employee_leaves_for_the_year + "' ", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();

                    // this.coustamerTableAdapter.Fill(this.toyshopDataSet.setting component);
                    // clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string Employee_leaves_for_the_year = txt_Leaves.Text;
            if (Employee_leaves_for_the_year == "")
            {
                MessageBox.Show("Error: please fill NIC first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("select *from Coustamer where nic= '" + txt_Leaves + "'");
                    SqlDataReader myR = cmd.ExecuteReader();
                    if (myR.HasRows)
                    {
                        while (myR.Read())
                        {
                            datetime_month_Start.Text = myR["monthstart"].ToString();
                            datetime_month_End.Text = myR["mouthend"].ToString();
                            txt_daycount.Text = myR["daycount"].ToString();
                            txt_holidays.Text = myR["holidays"].ToString();
                            txt_Working_Days.Text = myR["working_Days"].ToString();
                            txt_Tax_Rate.Text = myR["Tax_Rate"].ToString();
                            txt_Leaves.Text = myR["Leaves"].ToString();  

                            button2.Enabled = true;
                            button3.Enabled = true;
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

        private void txt_daycount_TextChanged(object sender, EventArgs e)
        {

        }

        private void Setting_component_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'toyshopDataSet3.SettingComponentTable' table. You can move, or remove it, as needed.
            this.settingComponentTableTableAdapter.Fill(this.toyshopDataSet3.SettingComponentTable);

        }
    }
}
