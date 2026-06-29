namespace WindowsFormsApp2
{
    partial class Setting_component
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_component));
            this.coustamerTableAdapter = new WindowsFormsApp2.toyshopDataSetTableAdapters.CoustamerTableAdapter();
            this.txt_daycount = new System.Windows.Forms.TextBox();
            this.txt_Working_Days = new System.Windows.Forms.TextBox();
            this.txt_holidays = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.datetime_month_End = new System.Windows.Forms.DateTimePicker();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.button5 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.toyshopDataSet = new WindowsFormsApp2.toyshopDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.datetime_month_Start = new System.Windows.Forms.DateTimePicker();
            this.txt_Tax_Rate = new System.Windows.Forms.TextBox();
            this.txt_Leaves = new System.Windows.Forms.TextBox();
            this.coustamerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.Month_Picker = new System.Windows.Forms.MonthCalendar();
            this.button3 = new System.Windows.Forms.Button();
            this.toyshopDataSet3 = new WindowsFormsApp2.toyshopDataSet3();
            this.settingComponentTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.settingComponentTableTableAdapter = new WindowsFormsApp2.toyshopDataSet3TableAdapters.SettingComponentTableTableAdapter();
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
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coustamerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingComponentTableBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // coustamerTableAdapter
            // 
            this.coustamerTableAdapter.ClearBeforeFill = true;
            // 
            // txt_daycount
            // 
            this.txt_daycount.Location = new System.Drawing.Point(221, 36);
            this.txt_daycount.Margin = new System.Windows.Forms.Padding(2);
            this.txt_daycount.Name = "txt_daycount";
            this.txt_daycount.Size = new System.Drawing.Size(172, 21);
            this.txt_daycount.TabIndex = 91;
            this.txt_daycount.Text = " ";
            this.txt_daycount.TextChanged += new System.EventHandler(this.txt_daycount_TextChanged);
            // 
            // txt_Working_Days
            // 
            this.txt_Working_Days.Location = new System.Drawing.Point(221, 143);
            this.txt_Working_Days.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Working_Days.Name = "txt_Working_Days";
            this.txt_Working_Days.Size = new System.Drawing.Size(172, 21);
            this.txt_Working_Days.TabIndex = 89;
            // 
            // txt_holidays
            // 
            this.txt_holidays.Location = new System.Drawing.Point(221, 91);
            this.txt_holidays.Margin = new System.Windows.Forms.Padding(2);
            this.txt_holidays.Name = "txt_holidays";
            this.txt_holidays.Size = new System.Drawing.Size(172, 21);
            this.txt_holidays.TabIndex = 88;
            this.txt_holidays.TextChanged += new System.EventHandler(this.txt_holidays_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(31, 143);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(125, 21);
            this.label15.TabIndex = 87;
            this.label15.Text = "Working Days :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(31, 89);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(77, 21);
            this.label13.TabIndex = 85;
            this.label13.Text = "Holidays";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.txt_daycount);
            this.groupBox2.Controls.Add(this.txt_Working_Days);
            this.groupBox2.Controls.Add(this.txt_holidays);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(35, 159);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(430, 209);
            this.groupBox2.TabIndex = 110;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Monthly Day Count";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(31, 32);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 21);
            this.label12.TabIndex = 84;
            this.label12.Text = "Day Count:";
            // 
            // datetime_month_End
            // 
            this.datetime_month_End.Location = new System.Drawing.Point(213, 135);
            this.datetime_month_End.Margin = new System.Windows.Forms.Padding(2);
            this.datetime_month_End.Name = "datetime_month_End";
            this.datetime_month_End.Size = new System.Drawing.Size(253, 20);
            this.datetime_month_End.TabIndex = 109;
            this.datetime_month_End.ValueChanged += new System.EventHandler(this.datetime_month_End_ValueChanged);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(568, 543);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 45);
            this.button2.TabIndex = 108;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = false;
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
            this.dataGridView1.DataSource = this.settingComponentTableBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(479, 236);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(890, 258);
            this.dataGridView1.TabIndex = 103;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.White;
            this.button7.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.Location = new System.Drawing.Point(904, 543);
            this.button7.Margin = new System.Windows.Forms.Padding(2);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(122, 45);
            this.button7.TabIndex = 107;
            this.button7.Text = "Exit";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.White;
            this.button6.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(738, 543);
            this.button6.Margin = new System.Windows.Forms.Padding(2);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(122, 45);
            this.button6.TabIndex = 106;
            this.button6.Text = "Clear All";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(26, 93);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(194, 21);
            this.label7.TabIndex = 94;
            this.label7.Text = "Start Date of the Month:";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(228, 543);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(122, 45);
            this.button4.TabIndex = 104;
            this.button4.Text = "Update";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 135);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 21);
            this.label5.TabIndex = 92;
            this.label5.Text = "End Date of the Month:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(66, 390);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 21);
            this.label4.TabIndex = 91;
            this.label4.Text = "Tax Rate :";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.White;
            this.button5.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(400, 543);
            this.button5.Margin = new System.Windows.Forms.Padding(2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(122, 45);
            this.button5.TabIndex = 105;
            this.button5.Text = "Delete";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(66, 464);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(238, 21);
            this.label3.TabIndex = 90;
            this.label3.Text = "Employee leaves for the year :";
            // 
            // toyshopDataSet
            // 
            this.toyshopDataSet.DataSetName = "toyshopDataSet";
            this.toyshopDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(268, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(471, 63);
            this.label1.TabIndex = 89;
            this.label1.Text = "Setting Component";
            // 
            // datetime_month_Start
            // 
            this.datetime_month_Start.Location = new System.Drawing.Point(216, 95);
            this.datetime_month_Start.Margin = new System.Windows.Forms.Padding(2);
            this.datetime_month_Start.Name = "datetime_month_Start";
            this.datetime_month_Start.Size = new System.Drawing.Size(253, 20);
            this.datetime_month_Start.TabIndex = 101;
            this.datetime_month_Start.ValueChanged += new System.EventHandler(this.datetime_month_Start_ValueChanged);
            // 
            // txt_Tax_Rate
            // 
            this.txt_Tax_Rate.Location = new System.Drawing.Point(297, 393);
            this.txt_Tax_Rate.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Tax_Rate.Name = "txt_Tax_Rate";
            this.txt_Tax_Rate.Size = new System.Drawing.Size(172, 20);
            this.txt_Tax_Rate.TabIndex = 98;
            // 
            // txt_Leaves
            // 
            this.txt_Leaves.Location = new System.Drawing.Point(297, 464);
            this.txt_Leaves.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Leaves.Name = "txt_Leaves";
            this.txt_Leaves.Size = new System.Drawing.Size(172, 20);
            this.txt_Leaves.TabIndex = 97;
            // 
            // coustamerBindingSource
            // 
            this.coustamerBindingSource.DataMember = "Coustamer";
            this.coustamerBindingSource.DataSource = this.toyshopDataSet;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(62, 543);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 45);
            this.button1.TabIndex = 111;
            this.button1.Text = "Add New Record";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Month_Picker
            // 
            this.Month_Picker.Location = new System.Drawing.Point(850, 45);
            this.Month_Picker.Margin = new System.Windows.Forms.Padding(7);
            this.Month_Picker.Name = "Month_Picker";
            this.Month_Picker.TabIndex = 112;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(1106, 58);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(122, 45);
            this.button3.TabIndex = 113;
            this.button3.Text = "Search";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // toyshopDataSet3
            // 
            this.toyshopDataSet3.DataSetName = "toyshopDataSet3";
            this.toyshopDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // settingComponentTableBindingSource
            // 
            this.settingComponentTableBindingSource.DataMember = "SettingComponentTable";
            this.settingComponentTableBindingSource.DataSource = this.toyshopDataSet3;
            // 
            // settingComponentTableTableAdapter
            // 
            this.settingComponentTableTableAdapter.ClearBeforeFill = true;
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
            // Setting_component
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1370, 609);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.Month_Picker);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.datetime_month_End);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.datetime_month_Start);
            this.Controls.Add(this.txt_Tax_Rate);
            this.Controls.Add(this.txt_Leaves);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Setting_component";
            this.Text = "Setting_component";
            this.Load += new System.EventHandler(this.Setting_component_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coustamerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toyshopDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingComponentTableBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private toyshopDataSetTableAdapters.CoustamerTableAdapter coustamerTableAdapter;
        private System.Windows.Forms.TextBox txt_daycount;
        private System.Windows.Forms.TextBox txt_Working_Days;
        private System.Windows.Forms.TextBox txt_holidays;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker datetime_month_End;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label3;
        private toyshopDataSet toyshopDataSet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker datetime_month_Start;
        private System.Windows.Forms.TextBox txt_Tax_Rate;
        private System.Windows.Forms.TextBox txt_Leaves;
        private System.Windows.Forms.BindingSource coustamerBindingSource;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.MonthCalendar Month_Picker;
        private System.Windows.Forms.Button button3;
        private toyshopDataSet3 toyshopDataSet3;
        private System.Windows.Forms.BindingSource settingComponentTableBindingSource;
        private toyshopDataSet3TableAdapters.SettingComponentTableTableAdapter settingComponentTableTableAdapter;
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