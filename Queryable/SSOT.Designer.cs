namespace Queryable
{
    partial class SSOT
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SSOT));
            this.sSOTDrugListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet1 = new Queryable.DataSet1();
            this.SSOT_Drug_List_TableTableAdapter = new Queryable.DataSet1TableAdapters.SSOT_Drug_List_TableTableAdapter();
            this.lbx_available = new System.Windows.Forms.ListBox();
            this.fieldListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.field_ListTableAdapter = new Queryable.DataSet1TableAdapters.Field_ListTableAdapter();
            this.lbx_selected = new System.Windows.Forms.ListBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Add_all = new System.Windows.Forms.Button();
            this.btn_Remove = new System.Windows.Forms.Button();
            this.btn_Remove_all = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.dgv_Results = new System.Windows.Forms.DataGridView();
            this.lbl_AvailableFields = new System.Windows.Forms.Label();
            this.lbl_Selected_Fields = new System.Windows.Forms.Label();
            this.lbl_Filters = new System.Windows.Forms.Label();
            this.cbx_Field = new System.Windows.Forms.ComboBox();
            this.cbx_Operator = new System.Windows.Forms.ComboBox();
            this.btn_AddFilter = new System.Windows.Forms.Button();
            this.txt_Values = new System.Windows.Forms.TextBox();
            this.txt_Values2 = new System.Windows.Forms.TextBox();
            this.lbx_Filters = new System.Windows.Forms.ListBox();
            this.btn_ClearFilter = new System.Windows.Forms.Button();
            this.btn_Export = new System.Windows.Forms.Button();
            this.lbl_RecordCount = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.lbl_SavedSearches = new System.Windows.Forms.Label();
            this.btn_RemoveFilter = new System.Windows.Forms.Button();
            this.dgv_SavedSearch = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.cbx_Users = new System.Windows.Forms.ComboBox();
            this.txt_instruction = new System.Windows.Forms.TextBox();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_Up = new System.Windows.Forms.Button();
            this.btn_Down = new System.Windows.Forms.Button();
            this.btn_DownAll = new System.Windows.Forms.Button();
            this.btn_UpAll = new System.Windows.Forms.Button();
            this.linkDesc = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.sSOTDrugListBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldListBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Results)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SavedSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // sSOTDrugListBindingSource
            // 
            this.sSOTDrugListBindingSource.DataMember = "SSOT_Drug_List_Table";
            this.sSOTDrugListBindingSource.DataSource = this.dataSet1;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // SSOT_Drug_List_TableTableAdapter
            // 
            this.SSOT_Drug_List_TableTableAdapter.ClearBeforeFill = true;
            // 
            // lbx_available
            // 
            this.lbx_available.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.lbx_available.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbx_available.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.fieldListBindingSource, "Column_Name", true));
            this.lbx_available.DisplayMember = "Column_Name";
            this.lbx_available.FormattingEnabled = true;
            this.lbx_available.Location = new System.Drawing.Point(17, 195);
            this.lbx_available.Margin = new System.Windows.Forms.Padding(8);
            this.lbx_available.Name = "lbx_available";
            this.lbx_available.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lbx_available.Size = new System.Drawing.Size(184, 223);
            this.lbx_available.TabIndex = 1;
            this.lbx_available.ValueMember = "Column_Name";
            this.lbx_available.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.lbx_available_Format);
            // 
            // fieldListBindingSource
            // 
            this.fieldListBindingSource.DataMember = "Field_List";
            this.fieldListBindingSource.DataSource = this.dataSet1;
            // 
            // field_ListTableAdapter
            // 
            this.field_ListTableAdapter.ClearBeforeFill = true;
            // 
            // lbx_selected
            // 
            this.lbx_selected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.lbx_selected.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbx_selected.FormattingEnabled = true;
            this.lbx_selected.Location = new System.Drawing.Point(325, 195);
            this.lbx_selected.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.lbx_selected.Name = "lbx_selected";
            this.lbx_selected.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lbx_selected.Size = new System.Drawing.Size(184, 223);
            this.lbx_selected.TabIndex = 6;
            this.lbx_selected.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.lbx_selected_Format);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Add.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Add.FlatAppearance.BorderSize = 0;
            this.btn_Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Add.Location = new System.Drawing.Point(217, 238);
            this.btn_Add.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(94, 23);
            this.btn_Add.TabIndex = 2;
            this.btn_Add.Text = "add >";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Add_KeyDown);
            this.btn_Add.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Add_MouseClick);
            // 
            // btn_Add_all
            // 
            this.btn_Add_all.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Add_all.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Add_all.FlatAppearance.BorderSize = 0;
            this.btn_Add_all.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Add_all.Location = new System.Drawing.Point(217, 276);
            this.btn_Add_all.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Add_all.Name = "btn_Add_all";
            this.btn_Add_all.Size = new System.Drawing.Size(94, 23);
            this.btn_Add_all.TabIndex = 3;
            this.btn_Add_all.Text = "add all >>";
            this.btn_Add_all.UseVisualStyleBackColor = false;
            this.btn_Add_all.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Add_all_KeyDown);
            this.btn_Add_all.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Add_all_MouseClick);
            // 
            // btn_Remove
            // 
            this.btn_Remove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Remove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Remove.FlatAppearance.BorderSize = 0;
            this.btn_Remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Remove.Location = new System.Drawing.Point(217, 315);
            this.btn_Remove.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Remove.Name = "btn_Remove";
            this.btn_Remove.Size = new System.Drawing.Size(94, 23);
            this.btn_Remove.TabIndex = 4;
            this.btn_Remove.Text = "remove <";
            this.btn_Remove.UseVisualStyleBackColor = false;
            this.btn_Remove.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Remove_KeyDown);
            this.btn_Remove.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Remove_MouseClick);
            // 
            // btn_Remove_all
            // 
            this.btn_Remove_all.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Remove_all.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Remove_all.FlatAppearance.BorderSize = 0;
            this.btn_Remove_all.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Remove_all.Location = new System.Drawing.Point(217, 356);
            this.btn_Remove_all.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Remove_all.Name = "btn_Remove_all";
            this.btn_Remove_all.Size = new System.Drawing.Size(94, 23);
            this.btn_Remove_all.TabIndex = 5;
            this.btn_Remove_all.Text = "remove all <<";
            this.btn_Remove_all.UseVisualStyleBackColor = false;
            this.btn_Remove_all.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Remove_all_KeyDown);
            this.btn_Remove_all.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Remove_all_MouseClick);
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Search.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Search.FlatAppearance.BorderSize = 0;
            this.btn_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Search.Location = new System.Drawing.Point(1249, 395);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(84, 23);
            this.btn_Search.TabIndex = 21;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Search_KeyDown);
            this.btn_Search.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Search_MouseClick);
            // 
            // dgv_Results
            // 
            this.dgv_Results.AllowUserToAddRows = false;
            this.dgv_Results.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.dgv_Results.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgv_Results.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(99)))), ((int)(((byte)(101)))));
            this.dgv_Results.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Results.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Results.Location = new System.Drawing.Point(461, 460);
            this.dgv_Results.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgv_Results.Name = "dgv_Results";
            this.dgv_Results.ReadOnly = true;
            this.dgv_Results.Size = new System.Drawing.Size(872, 262);
            this.dgv_Results.TabIndex = 8;
            // 
            // lbl_AvailableFields
            // 
            this.lbl_AvailableFields.AutoSize = true;
            this.lbl_AvailableFields.BackColor = System.Drawing.Color.Transparent;
            this.lbl_AvailableFields.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_AvailableFields.Location = new System.Drawing.Point(14, 176);
            this.lbl_AvailableFields.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_AvailableFields.Name = "lbl_AvailableFields";
            this.lbl_AvailableFields.Size = new System.Drawing.Size(115, 16);
            this.lbl_AvailableFields.TabIndex = 100;
            this.lbl_AvailableFields.Text = "Available Fields";
            // 
            // lbl_Selected_Fields
            // 
            this.lbl_Selected_Fields.AutoSize = true;
            this.lbl_Selected_Fields.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Selected_Fields.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Selected_Fields.Location = new System.Drawing.Point(323, 176);
            this.lbl_Selected_Fields.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Selected_Fields.Name = "lbl_Selected_Fields";
            this.lbl_Selected_Fields.Size = new System.Drawing.Size(111, 16);
            this.lbl_Selected_Fields.TabIndex = 101;
            this.lbl_Selected_Fields.Text = "Selected Fields";
            // 
            // lbl_Filters
            // 
            this.lbl_Filters.AutoSize = true;
            this.lbl_Filters.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Filters.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Filters.Location = new System.Drawing.Point(967, 176);
            this.lbl_Filters.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Filters.Name = "lbl_Filters";
            this.lbl_Filters.Size = new System.Drawing.Size(50, 16);
            this.lbl_Filters.TabIndex = 102;
            this.lbl_Filters.Text = "Filters";
            // 
            // cbx_Field
            // 
            this.cbx_Field.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cbx_Field.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbx_Field.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.cbx_Field.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cbx_Field.FormattingEnabled = true;
            this.cbx_Field.Location = new System.Drawing.Point(656, 195);
            this.cbx_Field.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cbx_Field.Name = "cbx_Field";
            this.cbx_Field.Size = new System.Drawing.Size(142, 21);
            this.cbx_Field.TabIndex = 11;
            this.cbx_Field.Text = "Select Field";
            this.cbx_Field.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cbx_Field_Format);
            this.cbx_Field.Enter += new System.EventHandler(this.cbx_Field_Enter);
            // 
            // cbx_Operator
            // 
            this.cbx_Operator.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cbx_Operator.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbx_Operator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.cbx_Operator.FormattingEnabled = true;
            this.cbx_Operator.Items.AddRange(new object[] {
            "Contains",
            "Does not contain",
            "Contains any in a list",
            "Equal to",
            "Not equal to",
            "In a list",
            "Not in a list",
            "Less than",
            "Less than or equal to",
            "Greater than",
            "Greater than or equal to",
            "Between",
            "Not between"});
            this.cbx_Operator.Location = new System.Drawing.Point(656, 238);
            this.cbx_Operator.Margin = new System.Windows.Forms.Padding(4, 3, 2, 3);
            this.cbx_Operator.Name = "cbx_Operator";
            this.cbx_Operator.Size = new System.Drawing.Size(142, 21);
            this.cbx_Operator.TabIndex = 12;
            this.cbx_Operator.Text = "Operator";
            this.cbx_Operator.SelectedIndexChanged += new System.EventHandler(this.cbx_Operator_SelectedIndexChanged);
            this.cbx_Operator.Enter += new System.EventHandler(this.cbxOperator_Enter);
            // 
            // btn_AddFilter
            // 
            this.btn_AddFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_AddFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_AddFilter.FlatAppearance.BorderSize = 0;
            this.btn_AddFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddFilter.Location = new System.Drawing.Point(829, 238);
            this.btn_AddFilter.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_AddFilter.Name = "btn_AddFilter";
            this.btn_AddFilter.Size = new System.Drawing.Size(95, 23);
            this.btn_AddFilter.TabIndex = 15;
            this.btn_AddFilter.Text = "Add Filter >";
            this.btn_AddFilter.UseVisualStyleBackColor = false;
            this.btn_AddFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_AddFilter_KeyDown);
            this.btn_AddFilter.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btn_AddFilter_MouseClick);
            // 
            // txt_Values
            // 
            this.txt_Values.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.txt_Values.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Values.Location = new System.Drawing.Point(656, 276);
            this.txt_Values.Margin = new System.Windows.Forms.Padding(4, 3, 2, 3);
            this.txt_Values.Multiline = true;
            this.txt_Values.Name = "txt_Values";
            this.txt_Values.Size = new System.Drawing.Size(121, 23);
            this.txt_Values.TabIndex = 13;
            this.txt_Values.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Values_KeyDown);
            // 
            // txt_Values2
            // 
            this.txt_Values2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.txt_Values2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Values2.Location = new System.Drawing.Point(656, 315);
            this.txt_Values2.Margin = new System.Windows.Forms.Padding(4, 3, 2, 3);
            this.txt_Values2.Multiline = true;
            this.txt_Values2.Name = "txt_Values2";
            this.txt_Values2.Size = new System.Drawing.Size(121, 23);
            this.txt_Values2.TabIndex = 14;
            this.txt_Values2.Visible = false;
            this.txt_Values2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Values2_KeyDown);
            // 
            // lbx_Filters
            // 
            this.lbx_Filters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.lbx_Filters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbx_Filters.FormattingEnabled = true;
            this.lbx_Filters.HorizontalScrollbar = true;
            this.lbx_Filters.Location = new System.Drawing.Point(970, 195);
            this.lbx_Filters.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.lbx_Filters.Name = "lbx_Filters";
            this.lbx_Filters.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lbx_Filters.Size = new System.Drawing.Size(210, 223);
            this.lbx_Filters.TabIndex = 18;
            // 
            // btn_ClearFilter
            // 
            this.btn_ClearFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_ClearFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_ClearFilter.FlatAppearance.BorderSize = 0;
            this.btn_ClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ClearFilter.Location = new System.Drawing.Point(829, 315);
            this.btn_ClearFilter.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_ClearFilter.Name = "btn_ClearFilter";
            this.btn_ClearFilter.Size = new System.Drawing.Size(95, 23);
            this.btn_ClearFilter.TabIndex = 17;
            this.btn_ClearFilter.Text = "Clear Filters <<";
            this.btn_ClearFilter.UseVisualStyleBackColor = false;
            this.btn_ClearFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_ClearFilter_KeyDown);
            this.btn_ClearFilter.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btn_ClearFilter_MouseClick);
            // 
            // btn_Export
            // 
            this.btn_Export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Export.FlatAppearance.BorderSize = 0;
            this.btn_Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Export.Location = new System.Drawing.Point(1249, 425);
            this.btn_Export.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Export.Name = "btn_Export";
            this.btn_Export.Size = new System.Drawing.Size(84, 23);
            this.btn_Export.TabIndex = 22;
            this.btn_Export.Text = "Export";
            this.btn_Export.UseVisualStyleBackColor = false;
            this.btn_Export.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Export_KeyDown);
            this.btn_Export.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btn_Export_MouseClick);
            // 
            // lbl_RecordCount
            // 
            this.lbl_RecordCount.AutoSize = true;
            this.lbl_RecordCount.BackColor = System.Drawing.Color.Transparent;
            this.lbl_RecordCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RecordCount.Location = new System.Drawing.Point(458, 441);
            this.lbl_RecordCount.Name = "lbl_RecordCount";
            this.lbl_RecordCount.Size = new System.Drawing.Size(0, 13);
            this.lbl_RecordCount.TabIndex = 24;
            this.lbl_RecordCount.TextChanged += new System.EventHandler(this.lbl_RecordCount_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(578, 195);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(20, 223);
            this.panel1.TabIndex = 103;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Save.FlatAppearance.BorderSize = 0;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Location = new System.Drawing.Point(1249, 296);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(84, 23);
            this.btn_Save.TabIndex = 20;
            this.btn_Save.Text = "Save Search";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // lbl_SavedSearches
            // 
            this.lbl_SavedSearches.AutoSize = true;
            this.lbl_SavedSearches.BackColor = System.Drawing.Color.Transparent;
            this.lbl_SavedSearches.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SavedSearches.Location = new System.Drawing.Point(14, 440);
            this.lbl_SavedSearches.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_SavedSearches.Name = "lbl_SavedSearches";
            this.lbl_SavedSearches.Size = new System.Drawing.Size(116, 16);
            this.lbl_SavedSearches.TabIndex = 104;
            this.lbl_SavedSearches.Text = "Saved Searches";
            // 
            // btn_RemoveFilter
            // 
            this.btn_RemoveFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_RemoveFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_RemoveFilter.FlatAppearance.BorderSize = 0;
            this.btn_RemoveFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RemoveFilter.Location = new System.Drawing.Point(829, 276);
            this.btn_RemoveFilter.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_RemoveFilter.Name = "btn_RemoveFilter";
            this.btn_RemoveFilter.Size = new System.Drawing.Size(95, 23);
            this.btn_RemoveFilter.TabIndex = 16;
            this.btn_RemoveFilter.Text = "Remove Filter <";
            this.btn_RemoveFilter.UseVisualStyleBackColor = false;
            this.btn_RemoveFilter.Click += new System.EventHandler(this.btn_RemoveFilter_Click);
            // 
            // dgv_SavedSearch
            // 
            this.dgv_SavedSearch.AllowUserToAddRows = false;
            this.dgv_SavedSearch.AllowUserToDeleteRows = false;
            this.dgv_SavedSearch.AllowUserToOrderColumns = true;
            this.dgv_SavedSearch.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(165)))), ((int)(((byte)(165)))));
            this.dgv_SavedSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_SavedSearch.Location = new System.Drawing.Point(17, 460);
            this.dgv_SavedSearch.Name = "dgv_SavedSearch";
            this.dgv_SavedSearch.Size = new System.Drawing.Size(391, 210);
            this.dgv_SavedSearch.TabIndex = 31;
            this.dgv_SavedSearch.SelectionChanged += new System.EventHandler(this.dgv_SavedSearch_SelectionChanged);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(436, 460);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(20, 261);
            this.panel2.TabIndex = 32;
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Delete.FlatAppearance.BorderSize = 0;
            this.btn_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete.Location = new System.Drawing.Point(17, 698);
            this.btn_Delete.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(84, 23);
            this.btn_Delete.TabIndex = 24;
            this.btn_Delete.Text = "Delete Search";
            this.btn_Delete.UseVisualStyleBackColor = false;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // cbx_Users
            // 
            this.cbx_Users.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cbx_Users.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbx_Users.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.cbx_Users.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cbx_Users.FormattingEnabled = true;
            this.cbx_Users.Location = new System.Drawing.Point(291, 435);
            this.cbx_Users.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cbx_Users.Name = "cbx_Users";
            this.cbx_Users.Size = new System.Drawing.Size(117, 21);
            this.cbx_Users.TabIndex = 23;
            this.cbx_Users.Text = "Select User";
            this.cbx_Users.SelectedIndexChanged += new System.EventHandler(this.cbx_Users_SelectedIndexChanged);
            // 
            // txt_instruction
            // 
            this.txt_instruction.AcceptsReturn = true;
            this.txt_instruction.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_instruction.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_instruction.Location = new System.Drawing.Point(117, 676);
            this.txt_instruction.Multiline = true;
            this.txt_instruction.Name = "txt_instruction";
            this.txt_instruction.Size = new System.Drawing.Size(291, 45);
            this.txt_instruction.TabIndex = 35;
            this.txt_instruction.Text = resources.GetString("txt_instruction.Text");
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Refresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_Refresh.FlatAppearance.BorderSize = 0;
            this.btn_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Refresh.Location = new System.Drawing.Point(1249, 193);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(84, 23);
            this.btn_Refresh.TabIndex = 19;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // btn_Up
            // 
            this.btn_Up.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Up.FlatAppearance.BorderSize = 0;
            this.btn_Up.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Up.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Up.Location = new System.Drawing.Point(523, 275);
            this.btn_Up.Name = "btn_Up";
            this.btn_Up.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.btn_Up.Size = new System.Drawing.Size(38, 24);
            this.btn_Up.TabIndex = 8;
            this.btn_Up.Text = "⋀";
            this.btn_Up.UseVisualStyleBackColor = false;
            this.btn_Up.Click += new System.EventHandler(this.btn_Up_Click);
            // 
            // btn_Down
            // 
            this.btn_Down.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Down.FlatAppearance.BorderSize = 0;
            this.btn_Down.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Down.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Down.Location = new System.Drawing.Point(523, 314);
            this.btn_Down.Name = "btn_Down";
            this.btn_Down.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btn_Down.Size = new System.Drawing.Size(38, 24);
            this.btn_Down.TabIndex = 9;
            this.btn_Down.Text = "⋁";
            this.btn_Down.UseVisualStyleBackColor = false;
            this.btn_Down.Click += new System.EventHandler(this.btn_Down_Click);
            // 
            // btn_DownAll
            // 
            this.btn_DownAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_DownAll.FlatAppearance.BorderSize = 0;
            this.btn_DownAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DownAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btn_DownAll.Location = new System.Drawing.Point(523, 355);
            this.btn_DownAll.Name = "btn_DownAll";
            this.btn_DownAll.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btn_DownAll.Size = new System.Drawing.Size(38, 24);
            this.btn_DownAll.TabIndex = 10;
            this.btn_DownAll.Text = "⋁⋁";
            this.btn_DownAll.UseVisualStyleBackColor = false;
            this.btn_DownAll.Click += new System.EventHandler(this.btn_DownAll_Click);
            // 
            // btn_UpAll
            // 
            this.btn_UpAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_UpAll.FlatAppearance.BorderSize = 0;
            this.btn_UpAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UpAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_UpAll.Location = new System.Drawing.Point(523, 238);
            this.btn_UpAll.Margin = new System.Windows.Forms.Padding(0);
            this.btn_UpAll.Name = "btn_UpAll";
            this.btn_UpAll.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btn_UpAll.Size = new System.Drawing.Size(38, 24);
            this.btn_UpAll.TabIndex = 7;
            this.btn_UpAll.Text = "⋀⋀";
            this.btn_UpAll.UseVisualStyleBackColor = false;
            this.btn_UpAll.Click += new System.EventHandler(this.btn_UpAll_Click);
            // 
            // linkDesc
            // 
            this.linkDesc.AutoSize = true;
            this.linkDesc.Location = new System.Drawing.Point(134, 177);
            this.linkDesc.Name = "linkDesc";
            this.linkDesc.Size = new System.Drawing.Size(65, 13);
            this.linkDesc.TabIndex = 105;
            this.linkDesc.TabStop = true;
            this.linkDesc.Text = "Descriptions";
            this.linkDesc.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkDesc_LinkClicked);
            // 
            // SSOT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1426, 735);
            this.Controls.Add(this.linkDesc);
            this.Controls.Add(this.btn_UpAll);
            this.Controls.Add(this.btn_DownAll);
            this.Controls.Add(this.btn_Down);
            this.Controls.Add(this.btn_Up);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.txt_instruction);
            this.Controls.Add(this.cbx_Users);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgv_SavedSearch);
            this.Controls.Add(this.btn_RemoveFilter);
            this.Controls.Add(this.lbl_SavedSearches);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbl_RecordCount);
            this.Controls.Add(this.btn_Export);
            this.Controls.Add(this.btn_ClearFilter);
            this.Controls.Add(this.lbx_Filters);
            this.Controls.Add(this.txt_Values2);
            this.Controls.Add(this.txt_Values);
            this.Controls.Add(this.btn_AddFilter);
            this.Controls.Add(this.cbx_Operator);
            this.Controls.Add(this.cbx_Field);
            this.Controls.Add(this.lbl_Filters);
            this.Controls.Add(this.lbl_Selected_Fields);
            this.Controls.Add(this.lbl_AvailableFields);
            this.Controls.Add(this.dgv_Results);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.btn_Remove_all);
            this.Controls.Add(this.btn_Remove);
            this.Controls.Add(this.btn_Add_all);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.lbx_selected);
            this.Controls.Add(this.lbx_available);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "SSOT";
            this.Text = "Single Source of Truth Drug List";
            this.Load += new System.EventHandler(this.Form_SSOT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sSOTDrugListBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldListBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Results)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SavedSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        

        #endregion
        private DataSet1 dataSet1;
        private System.Windows.Forms.BindingSource sSOTDrugListBindingSource;
        private DataSet1TableAdapters.SSOT_Drug_List_TableTableAdapter SSOT_Drug_List_TableTableAdapter;
        private System.Windows.Forms.ListBox lbx_available;
        private System.Windows.Forms.BindingSource fieldListBindingSource;
        private DataSet1TableAdapters.Field_ListTableAdapter field_ListTableAdapter;
        private System.Windows.Forms.ListBox lbx_selected;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Add_all;
        private System.Windows.Forms.Button btn_Remove;
        private System.Windows.Forms.Button btn_Remove_all;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.DataGridView dgv_Results;
        private System.Windows.Forms.Label lbl_AvailableFields;
        private System.Windows.Forms.Label lbl_Selected_Fields;
        private System.Windows.Forms.Label lbl_Filters;
        private System.Windows.Forms.ComboBox cbx_Field;
        private System.Windows.Forms.ComboBox cbx_Operator;
        private System.Windows.Forms.Button btn_AddFilter;
        private System.Windows.Forms.TextBox txt_Values;
        private System.Windows.Forms.TextBox txt_Values2;
        private System.Windows.Forms.ListBox lbx_Filters;
        private System.Windows.Forms.Button btn_ClearFilter;
        private System.Windows.Forms.Button btn_Export;
        private System.Windows.Forms.Label lbl_RecordCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label lbl_SavedSearches;
        private System.Windows.Forms.Button btn_RemoveFilter;
        private System.Windows.Forms.DataGridView dgv_SavedSearch;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.ComboBox cbx_Users;
        private System.Windows.Forms.TextBox txt_instruction;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Button btn_Up;
        private System.Windows.Forms.Button btn_Down;
        private System.Windows.Forms.Button btn_DownAll;
        private System.Windows.Forms.Button btn_UpAll;
        private System.Windows.Forms.LinkLabel linkDesc;
    }
}

