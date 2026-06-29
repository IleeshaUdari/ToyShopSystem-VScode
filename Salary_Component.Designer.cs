namespace WindowsFormsApp2
{
    partial class Salary_Component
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Salary_Component));
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_Rate = new System.Windows.Forms.TextBox();
            this.txt_Allowance = new System.Windows.Forms.TextBox();
            this.txt_salary = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button7 = new System.Windows.Forms.Button();
            this.txt_nic = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.Lable10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.coustamerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.toyshopDataSet = new WindowsFormsApp2.toyshopDataSet();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.datetime_Start = new System.Windows.Forms.DateTimePicker();
            this.txt_Tax_Rate = new System.Windows.Forms.TextBox();
            this.txt_Hours = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.coustamerTableAdapter = new WindowsFormsApp2.toyshopDataSetTableAdapters.CoustamerTableAdapter();
            this.txt_Base_Pay = new System.Windows.Forms.TextBox();
            this.txt_Value = new System.Windows.Forms.TextBox();
            this.dateTime_End = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txt_working_Days = new System.Windows.Forms.TextBox();
            this.txt_No_Pay_Days = new System.Windows.Forms.TextBox();
            this.txt_Leaves = new System.Windows.Forms.TextBox();
            this.Employee_worked_Days = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txt_Tax_Value = new System.Windows.Forms.TextBox();
            this.txt_No_Pay_Value = new System.Windows.Forms.TextBox();
            this.txt_Gross_Pay = new System.Windows.Forms.TextBox();
            this.toyshopDataSet4 = new WindowsFormsApp2.toyshopDataSet4();
            this.salaryTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salaryTableTableAdapter = new WindowsFormsApp2.toyshopDataSet4TableAdapters.SalaryTableTableAdapter();
            this.startDateOfTheMonthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endDateOfTheMonthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workingDaysDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeeWorkedDaysDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leavesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noPayDaysDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oTRateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allowanceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oTHoursDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taxRateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oTValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basePayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taxValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noPayValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grossPayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coustamerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryTableBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(495, 119);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 21);
            this.label11.TabIndex = 87;
            this.label11.Text = "Allowance :";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(495, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 21);
            this.label10.TabIndex = 86;
            this.label10.Text = "OT Rate :";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(495, 43);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 21);
            this.label9.TabIndex = 85;
            this.label9.Text = "Salary :";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txt_Rate
            // 
            this.txt_Rate.Location = new System.Drawing.Point(636, 84);
            this.txt_Rate.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Rate.Name = "txt_Rate";
            this.txt_Rate.Size = new System.Drawing.Size(147, 20);
            this.txt_Rate.TabIndex = 84;
            this.txt_Rate.TextChanged += new System.EventHandler(this.txt_Rate_TextChanged);
            // 
            // txt_Allowance
            // 
            this.txt_Allowance.Location = new System.Drawing.Point(636, 121);
            this.txt_Allowance.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Allowance.Name = "txt_Allowance";
            this.txt_Allowance.Size = new System.Drawing.Size(147, 20);
            this.txt_Allowance.TabIndex = 83;
            this.txt_Allowance.TextChanged += new System.EventHandler(this.txt_Allowance_TextChanged);
            // 
            // txt_salary
            // 
            this.txt_salary.Location = new System.Drawing.Point(636, 43);
            this.txt_salary.Margin = new System.Windows.Forms.Padding(2);
            this.txt_salary.Name = "txt_salary";
            this.txt_salary.Size = new System.Drawing.Size(147, 20);
            this.txt_salary.TabIndex = 82;
            this.txt_salary.TextChanged += new System.EventHandler(this.txt_salary_TextChanged);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(662, 607);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 45);
            this.button2.TabIndex = 81;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.startDateOfTheMonthDataGridViewTextBoxColumn,
            this.endDateOfTheMonthDataGridViewTextBoxColumn,
            this.workingDaysDataGridViewTextBoxColumn,
            this.employeeWorkedDaysDataGridViewTextBoxColumn,
            this.leavesDataGridViewTextBoxColumn,
            this.noPayDaysDataGridViewTextBoxColumn,
            this.salaryDataGridViewTextBoxColumn,
            this.oTRateDataGridViewTextBoxColumn,
            this.allowanceDataGridViewTextBoxColumn,
            this.oTHoursDataGridViewTextBoxColumn,
            this.taxRateDataGridViewTextBoxColumn,
            this.oTValueDataGridViewTextBoxColumn,
            this.basePayDataGridViewTextBoxColumn,
            this.taxValueDataGridViewTextBoxColumn,
            this.noPayValueDataGridViewTextBoxColumn,
            this.grossPayDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.salaryTableBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(851, 46);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(508, 192);
            this.dataGridView1.TabIndex = 75;
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.Location = new System.Drawing.Point(936, 607);
            this.button7.Margin = new System.Windows.Forms.Padding(2);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(122, 45);
            this.button7.TabIndex = 80;
            this.button7.Text = "Exit";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // txt_nic
            // 
            this.txt_nic.Location = new System.Drawing.Point(113, 38);
            this.txt_nic.Margin = new System.Windows.Forms.Padding(2);
            this.txt_nic.Name = "txt_nic";
            this.txt_nic.Size = new System.Drawing.Size(256, 20);
            this.txt_nic.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(378, 37);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(84, 30);
            this.button1.TabIndex = 2;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "NIC :";
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(800, 607);
            this.button6.Margin = new System.Windows.Forms.Padding(2);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(122, 45);
            this.button6.TabIndex = 79;
            this.button6.Text = "Clear All";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // Lable10
            // 
            this.Lable10.AutoSize = true;
            this.Lable10.BackColor = System.Drawing.Color.Transparent;
            this.Lable10.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lable10.Location = new System.Drawing.Point(879, 388);
            this.Lable10.Name = "Lable10";
            this.Lable10.Size = new System.Drawing.Size(93, 21);
            this.Lable10.TabIndex = 73;
            this.Lable10.Text = "Tax Value :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(39, 261);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(194, 21);
            this.label7.TabIndex = 63;
            this.label7.Text = "Start Date of the Month:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(872, 302);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 21);
            this.label6.TabIndex = 62;
            this.label6.Text = "Base Pay:";
            // 
            // coustamerBindingSource
            // 
            this.coustamerBindingSource.DataMember = "Coustamer";
            this.coustamerBindingSource.DataSource = this.toyshopDataSet;
            // 
            // toyshopDataSet
            // 
            this.toyshopDataSet.DataSetName = "toyshopDataSet";
            this.toyshopDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(1298, 302);
            this.button5.Margin = new System.Windows.Forms.Padding(2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(122, 45);
            this.button5.TabIndex = 78;
            this.button5.Text = "Cal Base Pay";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(1298, 454);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(122, 45);
            this.button4.TabIndex = 77;
            this.button4.Text = "Cal Gross Pay";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.txt_Allowance);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txt_nic);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_Rate);
            this.groupBox1.Controls.Add(this.txt_salary);
            this.groupBox1.Location = new System.Drawing.Point(34, 76);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(802, 162);
            this.groupBox1.TabIndex = 64;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search By NIC :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 302);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 21);
            this.label5.TabIndex = 61;
            this.label5.Text = "End Date of the Month:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(540, 375);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 21);
            this.label4.TabIndex = 60;
            this.label4.Text = "Tax Rate :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(538, 259);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 21);
            this.label3.TabIndex = 59;
            this.label3.Text = "OT hours :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(292, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(445, 63);
            this.label1.TabIndex = 58;
            this.label1.Text = "Salary Component";
            // 
            // datetime_Start
            // 
            this.datetime_Start.Location = new System.Drawing.Point(229, 262);
            this.datetime_Start.Margin = new System.Windows.Forms.Padding(2);
            this.datetime_Start.Name = "datetime_Start";
            this.datetime_Start.Size = new System.Drawing.Size(253, 20);
            this.datetime_Start.TabIndex = 70;
            this.datetime_Start.ValueChanged += new System.EventHandler(this.datetime_Start_ValueChanged);
            // 
            // txt_Tax_Rate
            // 
            this.txt_Tax_Rate.Location = new System.Drawing.Point(630, 375);
            this.txt_Tax_Rate.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Tax_Rate.Name = "txt_Tax_Rate";
            this.txt_Tax_Rate.Size = new System.Drawing.Size(110, 20);
            this.txt_Tax_Rate.TabIndex = 67;
            // 
            // txt_Hours
            // 
            this.txt_Hours.Location = new System.Drawing.Point(630, 262);
            this.txt_Hours.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Hours.Name = "txt_Hours";
            this.txt_Hours.Size = new System.Drawing.Size(110, 20);
            this.txt_Hours.TabIndex = 66;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(863, 264);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 21);
            this.label8.TabIndex = 65;
            this.label8.Text = "OT Value :";
            // 
            // coustamerTableAdapter
            // 
            this.coustamerTableAdapter.ClearBeforeFill = true;
            // 
            // txt_Base_Pay
            // 
            this.txt_Base_Pay.Location = new System.Drawing.Point(975, 300);
            this.txt_Base_Pay.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Base_Pay.Name = "txt_Base_Pay";
            this.txt_Base_Pay.Size = new System.Drawing.Size(206, 20);
            this.txt_Base_Pay.TabIndex = 69;
            this.txt_Base_Pay.TextChanged += new System.EventHandler(this.txt_Base_Pay_TextChanged);
            // 
            // txt_Value
            // 
            this.txt_Value.Location = new System.Drawing.Point(973, 264);
            this.txt_Value.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Value.Name = "txt_Value";
            this.txt_Value.Size = new System.Drawing.Size(209, 20);
            this.txt_Value.TabIndex = 68;
            this.txt_Value.TextChanged += new System.EventHandler(this.txt_email_TextChanged);
            // 
            // dateTime_End
            // 
            this.dateTime_End.Location = new System.Drawing.Point(226, 302);
            this.dateTime_End.Margin = new System.Windows.Forms.Padding(2);
            this.dateTime_End.Name = "dateTime_End";
            this.dateTime_End.Size = new System.Drawing.Size(253, 20);
            this.dateTime_End.TabIndex = 82;
            this.dateTime_End.ValueChanged += new System.EventHandler(this.dateTime_End_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.txt_working_Days);
            this.groupBox2.Controls.Add(this.txt_No_Pay_Days);
            this.groupBox2.Controls.Add(this.txt_Leaves);
            this.groupBox2.Controls.Add(this.Employee_worked_Days);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(34, 368);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(447, 284);
            this.groupBox2.TabIndex = 83;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "No Pay Day Count";
            // 
            // txt_working_Days
            // 
            this.txt_working_Days.Location = new System.Drawing.Point(221, 36);
            this.txt_working_Days.Margin = new System.Windows.Forms.Padding(2);
            this.txt_working_Days.Name = "txt_working_Days";
            this.txt_working_Days.Size = new System.Drawing.Size(172, 21);
            this.txt_working_Days.TabIndex = 91;
            this.txt_working_Days.Text = " ";
            this.txt_working_Days.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txt_No_Pay_Days
            // 
            this.txt_No_Pay_Days.Location = new System.Drawing.Point(221, 244);
            this.txt_No_Pay_Days.Margin = new System.Windows.Forms.Padding(2);
            this.txt_No_Pay_Days.Name = "txt_No_Pay_Days";
            this.txt_No_Pay_Days.Size = new System.Drawing.Size(172, 21);
            this.txt_No_Pay_Days.TabIndex = 90;
            // 
            // txt_Leaves
            // 
            this.txt_Leaves.Location = new System.Drawing.Point(221, 173);
            this.txt_Leaves.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Leaves.Name = "txt_Leaves";
            this.txt_Leaves.Size = new System.Drawing.Size(172, 21);
            this.txt_Leaves.TabIndex = 89;
            this.txt_Leaves.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Employee_worked_Days
            // 
            this.Employee_worked_Days.Location = new System.Drawing.Point(221, 104);
            this.Employee_worked_Days.Margin = new System.Windows.Forms.Padding(2);
            this.Employee_worked_Days.Name = "Employee_worked_Days";
            this.Employee_worked_Days.Size = new System.Drawing.Size(172, 21);
            this.Employee_worked_Days.TabIndex = 88;
            this.Employee_worked_Days.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(31, 173);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(69, 21);
            this.label15.TabIndex = 87;
            this.label15.Text = "Leaves :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(31, 244);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(110, 21);
            this.label14.TabIndex = 86;
            this.label14.Text = "No Pay Days:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(31, 102);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(199, 21);
            this.label13.TabIndex = 85;
            this.label13.Text = "Employee Worked Days :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(31, 32);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(121, 21);
            this.label12.TabIndex = 84;
            this.label12.Text = "Working Days:";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(879, 432);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(117, 21);
            this.label16.TabIndex = 84;
            this.label16.Text = "No Pay Value:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(879, 509);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(87, 21);
            this.label17.TabIndex = 85;
            this.label17.Text = "Gross Pay:";
            // 
            // txt_Tax_Value
            // 
            this.txt_Tax_Value.Location = new System.Drawing.Point(984, 391);
            this.txt_Tax_Value.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Tax_Value.Name = "txt_Tax_Value";
            this.txt_Tax_Value.Size = new System.Drawing.Size(206, 20);
            this.txt_Tax_Value.TabIndex = 86;
            // 
            // txt_No_Pay_Value
            // 
            this.txt_No_Pay_Value.Location = new System.Drawing.Point(984, 436);
            this.txt_No_Pay_Value.Margin = new System.Windows.Forms.Padding(2);
            this.txt_No_Pay_Value.Name = "txt_No_Pay_Value";
            this.txt_No_Pay_Value.Size = new System.Drawing.Size(206, 20);
            this.txt_No_Pay_Value.TabIndex = 87;
            this.txt_No_Pay_Value.TextChanged += new System.EventHandler(this.txt_No_Pay_Value_TextChanged);
            // 
            // txt_Gross_Pay
            // 
            this.txt_Gross_Pay.Location = new System.Drawing.Point(984, 511);
            this.txt_Gross_Pay.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Gross_Pay.Name = "txt_Gross_Pay";
            this.txt_Gross_Pay.Size = new System.Drawing.Size(206, 20);
            this.txt_Gross_Pay.TabIndex = 88;
            this.txt_Gross_Pay.TextChanged += new System.EventHandler(this.txt_Gross_Pay_TextChanged);
            // 
            // toyshopDataSet4
            // 
            this.toyshopDataSet4.DataSetName = "toyshopDataSet4";
            this.toyshopDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // salaryTableBindingSource
            // 
            this.salaryTableBindingSource.DataMember = "SalaryTable";
            this.salaryTableBindingSource.DataSource = this.toyshopDataSet4;
            // 
            // salaryTableTableAdapter
            // 
            this.salaryTableTableAdapter.ClearBeforeFill = true;
            // 
            // startDateOfTheMonthDataGridViewTextBoxColumn
            // 
            this.startDateOfTheMonthDataGridViewTextBoxColumn.DataPropertyName = "Start date of the month";
            this.startDateOfTheMonthDataGridViewTextBoxColumn.HeaderText = "Start date of the month";
            this.startDateOfTheMonthDataGridViewTextBoxColumn.Name = "startDateOfTheMonthDataGridViewTextBoxColumn";
            // 
            // endDateOfTheMonthDataGridViewTextBoxColumn
            // 
            this.endDateOfTheMonthDataGridViewTextBoxColumn.DataPropertyName = "End date of the month";
            this.endDateOfTheMonthDataGridViewTextBoxColumn.HeaderText = "End date of the month";
            this.endDateOfTheMonthDataGridViewTextBoxColumn.Name = "endDateOfTheMonthDataGridViewTextBoxColumn";
            // 
            // workingDaysDataGridViewTextBoxColumn
            // 
            this.workingDaysDataGridViewTextBoxColumn.DataPropertyName = "Working days";
            this.workingDaysDataGridViewTextBoxColumn.HeaderText = "Working days";
            this.workingDaysDataGridViewTextBoxColumn.Name = "workingDaysDataGridViewTextBoxColumn";
            // 
            // employeeWorkedDaysDataGridViewTextBoxColumn
            // 
            this.employeeWorkedDaysDataGridViewTextBoxColumn.DataPropertyName = "Employee worked days";
            this.employeeWorkedDaysDataGridViewTextBoxColumn.HeaderText = "Employee worked days";
            this.employeeWorkedDaysDataGridViewTextBoxColumn.Name = "employeeWorkedDaysDataGridViewTextBoxColumn";
            // 
            // leavesDataGridViewTextBoxColumn
            // 
            this.leavesDataGridViewTextBoxColumn.DataPropertyName = "Leaves";
            this.leavesDataGridViewTextBoxColumn.HeaderText = "Leaves";
            this.leavesDataGridViewTextBoxColumn.Name = "leavesDataGridViewTextBoxColumn";
            // 
            // noPayDaysDataGridViewTextBoxColumn
            // 
            this.noPayDaysDataGridViewTextBoxColumn.DataPropertyName = "No pay days";
            this.noPayDaysDataGridViewTextBoxColumn.HeaderText = "No pay days";
            this.noPayDaysDataGridViewTextBoxColumn.Name = "noPayDaysDataGridViewTextBoxColumn";
            // 
            // salaryDataGridViewTextBoxColumn
            // 
            this.salaryDataGridViewTextBoxColumn.DataPropertyName = "Salary";
            this.salaryDataGridViewTextBoxColumn.HeaderText = "Salary";
            this.salaryDataGridViewTextBoxColumn.Name = "salaryDataGridViewTextBoxColumn";
            // 
            // oTRateDataGridViewTextBoxColumn
            // 
            this.oTRateDataGridViewTextBoxColumn.DataPropertyName = "OT rate";
            this.oTRateDataGridViewTextBoxColumn.HeaderText = "OT rate";
            this.oTRateDataGridViewTextBoxColumn.Name = "oTRateDataGridViewTextBoxColumn";
            // 
            // allowanceDataGridViewTextBoxColumn
            // 
            this.allowanceDataGridViewTextBoxColumn.DataPropertyName = "Allowance";
            this.allowanceDataGridViewTextBoxColumn.HeaderText = "Allowance";
            this.allowanceDataGridViewTextBoxColumn.Name = "allowanceDataGridViewTextBoxColumn";
            // 
            // oTHoursDataGridViewTextBoxColumn
            // 
            this.oTHoursDataGridViewTextBoxColumn.DataPropertyName = "OT hours";
            this.oTHoursDataGridViewTextBoxColumn.HeaderText = "OT hours";
            this.oTHoursDataGridViewTextBoxColumn.Name = "oTHoursDataGridViewTextBoxColumn";
            // 
            // taxRateDataGridViewTextBoxColumn
            // 
            this.taxRateDataGridViewTextBoxColumn.DataPropertyName = "Tax rate";
            this.taxRateDataGridViewTextBoxColumn.HeaderText = "Tax rate";
            this.taxRateDataGridViewTextBoxColumn.Name = "taxRateDataGridViewTextBoxColumn";
            // 
            // oTValueDataGridViewTextBoxColumn
            // 
            this.oTValueDataGridViewTextBoxColumn.DataPropertyName = "OT value";
            this.oTValueDataGridViewTextBoxColumn.HeaderText = "OT value";
            this.oTValueDataGridViewTextBoxColumn.Name = "oTValueDataGridViewTextBoxColumn";
            // 
            // basePayDataGridViewTextBoxColumn
            // 
            this.basePayDataGridViewTextBoxColumn.DataPropertyName = "Base pay";
            this.basePayDataGridViewTextBoxColumn.HeaderText = "Base pay";
            this.basePayDataGridViewTextBoxColumn.Name = "basePayDataGridViewTextBoxColumn";
            // 
            // taxValueDataGridViewTextBoxColumn
            // 
            this.taxValueDataGridViewTextBoxColumn.DataPropertyName = "Tax value";
            this.taxValueDataGridViewTextBoxColumn.HeaderText = "Tax value";
            this.taxValueDataGridViewTextBoxColumn.Name = "taxValueDataGridViewTextBoxColumn";
            // 
            // noPayValueDataGridViewTextBoxColumn
            // 
            this.noPayValueDataGridViewTextBoxColumn.DataPropertyName = "No pay value";
            this.noPayValueDataGridViewTextBoxColumn.HeaderText = "No pay value";
            this.noPayValueDataGridViewTextBoxColumn.Name = "noPayValueDataGridViewTextBoxColumn";
            // 
            // grossPayDataGridViewTextBoxColumn
            // 
            this.grossPayDataGridViewTextBoxColumn.DataPropertyName = "Gross pay";
            this.grossPayDataGridViewTextBoxColumn.HeaderText = "Gross pay";
            this.grossPayDataGridViewTextBoxColumn.Name = "grossPayDataGridViewTextBoxColumn";
            // 
            // Salary_Component
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1370, 650);
            this.Controls.Add(this.txt_Gross_Pay);
            this.Controls.Add(this.txt_No_Pay_Value);
            this.Controls.Add(this.txt_Tax_Value);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dateTime_End);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.Lable10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.datetime_Start);
            this.Controls.Add(this.txt_Tax_Rate);
            this.Controls.Add(this.txt_Hours);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_Base_Pay);
            this.Controls.Add(this.txt_Value);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Salary_Component";
            this.Text = "Salary_Component";
            this.Load += new System.EventHandler(this.Salary_Component_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coustamerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryTableBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_Rate;
        private System.Windows.Forms.TextBox txt_Allowance;
        private System.Windows.Forms.TextBox txt_salary;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.TextBox txt_nic;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label Lable10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.BindingSource coustamerBindingSource;
        private toyshopDataSet toyshopDataSet;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker datetime_Start;
        private System.Windows.Forms.TextBox txt_Tax_Rate;
        private System.Windows.Forms.TextBox txt_Hours;
        private System.Windows.Forms.Label label8;
        private toyshopDataSetTableAdapters.CoustamerTableAdapter coustamerTableAdapter;
        private System.Windows.Forms.TextBox txt_Base_Pay;
        private System.Windows.Forms.TextBox txt_Value;
        private System.Windows.Forms.DateTimePicker dateTime_End;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_No_Pay_Days;
        private System.Windows.Forms.TextBox txt_Leaves;
        private System.Windows.Forms.TextBox Employee_worked_Days;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_working_Days;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txt_Tax_Value;
        private System.Windows.Forms.TextBox txt_No_Pay_Value;
        private System.Windows.Forms.TextBox txt_Gross_Pay;
        private toyshopDataSet4 toyshopDataSet4;
        private System.Windows.Forms.BindingSource salaryTableBindingSource;
        private toyshopDataSet4TableAdapters.SalaryTableTableAdapter salaryTableTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn startDateOfTheMonthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endDateOfTheMonthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn workingDaysDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeWorkedDaysDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn leavesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noPayDaysDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn salaryDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn oTRateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allowanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn oTHoursDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn taxRateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn oTValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn basePayDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn taxValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noPayValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn grossPayDataGridViewTextBoxColumn;
    }
}