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
    public partial class CustomerDetails : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-RR83DSJ;Initial Catalog=toyshop;Integrated Security=True;Trust Server Certificate=True");
        string id = "";


        void clearAll()
        {
            txt_nic.Clear();
            txt_lname.Clear();
            txt_fname.Clear();
            txt_email.Clear();
            txt_tel.Clear();

            // datetimepicker clear
            datetime_dob.Value = DateTime.Now;

            // clear Radio buttons
            radio_male.Checked = false;
            radio_female.Checked = false;

            // clear combobox
            combo_type.SelectedIndex = 0;
        }
        public CustomerDetails()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cus_nic = txt_nic.Text;
            if (cus_nic == "")
            {
                MessageBox.Show("Error: please fill NIC first");
            }else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("select *from Coustamer where nic= '" + cus_nic+"'");
                    SqlDataReader myR = cmd.ExecuteReader();
                    if (myR.HasRows)
                    {
                        while (myR.Read())
                        {  
                            id= myR["cid"].ToString();
                            txt_fname.Text = myR["fname"].ToString();
                            txt_lname.Text = myR["lname"].ToString();
                            txt_email.Text = myR["email"].ToString();
                            txt_nic.Text = myR["nic"].ToString();
                            txt_tel.Text = myR["tel"].ToString();

                            string gender = myR["gender"].ToString();
                            if (gender == "Male")
                            {
                                radio_male.Checked = true;
                            }
                            else
                            {
                                radio_female.Checked = true;
                            }

                            string dob_string = myR["dob"].ToString();
                            datetime_dob.Value = DateTime.Parse(dob_string);
                            combo_type.SelectedItem = myR["cus_type"].ToString();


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

        private void Lable10_Click(object sender, EventArgs e)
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txt_nic.Clear();
            txt_lname.Clear();
            txt_fname.Clear();
            txt_email.Clear();
            txt_tel.Clear();

            // datetimepicker clear
            datetime_dob.Value = DateTime.Now;

            // clear Radio buttons
            radio_male.Checked = false;
            radio_female.Checked = false;   
           
            // clear combobox
            combo_type.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string cus_nic = txt_nic.Text;
            string cus_fname = txt_fname.Text;
            string cus_lname = txt_lname.Text;
            string cus_email = txt_email.Text;
            string cus_tel = txt_tel.Text;

            //-----get value from datetimepicker
            string cus_dob = datetime_dob.Value.ToString("yyyy-MM-dd");

            //-----get value from radio button
            string cus_gender = "male";
            if (radio_female.Checked)
            {

                cus_gender = "female";

            }

            //------get value from combo_box
            string cus_type = combo_type.SelectedItem.ToString();


            if (cus_nic == "" || cus_fname == "" || cus_lname == ""
                || cus_email == "" || cus_dob == "" || cus_gender == "" ||
                cus_type == "" || cus_tel == "")
            {
                MessageBox.Show("Error : Fill all feilds first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("insert into Coustamer (nic,fname,lname,email,tel,dob,gender,ctype) values ('" + cus_nic + "','" + cus_fname + "','" + cus_lname + "','" + cus_email + "','" + cus_tel + "','" + cus_dob + "','" + cus_gender + "','" + cus_type + "')", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();
                    this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);
                    clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string cus_nic = txt_nic.Text;
            string cus_fname = txt_fname.Text;
            string cus_lname = txt_lname.Text;
            string cus_email = txt_email.Text;
            string cus_tel = txt_tel.Text;

            //-----get value from datetimepicker
            string cus_dob = datetime_dob.Value.ToString("yyyy-MM-dd");

            //-----get value from radio button
            string cus_gender = "male";
            if (radio_female.Checked)
            {

                cus_gender = "female";

            }

            //------get value from combo_box
            string cus_type = combo_type.SelectedItem.ToString();


            if (cus_nic == "" || cus_fname == "" || cus_lname == ""
                || cus_email == "" || cus_dob == "" || cus_gender == "" ||
                cus_type == "" || cus_tel == "")
            {
                MessageBox.Show("Error : Fill all feilds first");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Update Coustamer SET nic = '" + cus_nic + "', fname = '" + cus_fname + "',lname = '" + cus_lname + "', tel = '" + cus_tel + "',email = '" + cus_email + "', gender = '" + cus_gender + "', dob = '" + cus_dob + "', ctype = '" + cus_type + "' where cid='" + id + "' ", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();
                    this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);
                    clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
        }

        private void datetime_dob_ValueChanged(object sender, EventArgs e)
        {

        }

        private void combo_type_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string cus_nic = txt_nic.Text;
            if (cus_nic !="")
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully");
                    con.Close();
                    this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);
                    clearAll();
                }
                catch (Exception ee)
                {
                    MessageBox.Show("Error:" + ee.ToString());
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Error:Please fill NIC first");   
            }
        }

        private void CustomerDetails_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'toyshopDataSet1.customerTable' table. You can move, or remove it, as needed.
            this.customerTableTableAdapter.Fill(this.toyshopDataSet1.customerTable);
            // TODO: This line of code loads data into the 'toyshopDataSet.Coustamer' table. You can move, or remove it, as needed.
            this.coustamerTableAdapter.Fill(this.toyshopDataSet.Coustamer);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
