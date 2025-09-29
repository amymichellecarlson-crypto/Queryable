using Google.Apis.Bigquery.v2.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Google.Cloud.BigQuery.V2;
using System.Drawing.Drawing2D;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;

namespace Queryable
{
    public partial class SSOT : Form
    {
        private string currentUser = Environment.UserName;
        private BigQueryClient _bigQueryClient;

        public SSOT()
        {
            InitializeComponent();

            string userID = Environment.UserName;
            string formName = this.Name;
            Logger.Log(userID, formName);

            panel1.Paint += panel1_Paint;
            panel2.Paint += panel2_Paint;
            SetRoundedCorners1(btn_Add, 12, 2);
            SetRoundedCorners1(btn_Add_all, 12, 2);
            SetRoundedCorners1(btn_Remove, 12, 2);
            SetRoundedCorners1(btn_Remove_all, 12, 2);
            SetRoundedCorners1(btn_AddFilter, 12, 2);
            SetRoundedCorners1(btn_RemoveFilter, 12, 2);
            SetRoundedCorners1(btn_ClearFilter, 12, 2);
            SetRoundedCorners1(btn_Search, 12, 2);
            SetRoundedCorners1(btn_Export, 12, 2);
            SetRoundedCorners1(btn_Save, 12, 2);
            SetRoundedCorners1(btn_Refresh, 12, 2);
            SetRoundedCorners1(btn_UpAll, 12, 2);
            SetRoundedCorners1(btn_Up, 12, 2);
            SetRoundedCorners1(btn_Down, 12, 2);
            SetRoundedCorners1(btn_DownAll, 12, 2);
        }

        // when form loads, a query runs to collect column names for display and column types for background use
        private async void Form_SSOT_Load(object sender, EventArgs e)
        {
            try
            {
                _bigQueryClient = BigQueryClient.Create("prod-edap-ws-ae");
                //Load the icon from an .ico file
                Icon appIcon = new Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
                // set the application icon
                this.Icon = appIcon;
                // branded banner
                this.BackgroundImage = Image.FromFile("J:\\Public\\Queryable\\Admin Files\\Drug List Tool Header light.jpg");
                this.BackgroundImageLayout = ImageLayout.None;
                var client = BigQueryClient.Create("prod-edap-ws-ae");
                var queryx = @"SELECT Column_Name,concat(Column_Name,'|',data_type) as Column_Name2 FROM DL_Specialty.INFORMATION_SCHEMA.COLUMNS WHERE table_name = 'SSOT_Drug_List_Table'";
                var result =  await client.ExecuteQueryAsync(queryx, parameters: null);

                foreach (BigQueryRow row in result)
                {
                    var item = $"{row["Column_Name"]}";
                    lbx_available.Items.Add(item);
                }
                foreach (BigQueryRow row in result)
                {
                    var item = $"{row["Column_Name2"]}";
                    cbx_Field.Items.Add(item);
                }
                // Populate the DataGridView with saved queries
                FetchSavedQueriesForSelectedUser(currentUser);
                // Fill Dropdown box with User list to filter saved queries, and default select current user
                PopulateComboBoxWithUsers();
                cbx_Users.SelectedItem = currentUser;
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //moves highlighted fields from the available box to the selected box
        private void Add_MouseClick(object sender, EventArgs e)
        {
            try
            {
                while (lbx_available.SelectedItems.Count > 0)
                {
                    lbx_selected.Items.Add(lbx_available.SelectedItems[0]);
                    lbx_available.Items.Remove(lbx_available.SelectedItems[0]);
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //moves all fields from the available box to the selected box
        private void Add_all_MouseClick(object sender, EventArgs e)
        {
            try
            {
                foreach (var item in lbx_available.Items)
                {
                    lbx_selected.Items.Add(item);
                }
                lbx_available.Items.Clear();
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //moves highlighted fields from the selected box to the available box
        private void Remove_MouseClick(object sender, EventArgs e)
        {
            try
            {
                while (lbx_selected.SelectedItems.Count > 0)
                {
                    lbx_available.Items.Add(lbx_selected.SelectedItems[0]);
                    lbx_selected.Items.Remove(lbx_selected.SelectedItems[0]);
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //moves all fields from the selected box to the available box
        private void Remove_all_MouseClick(object sender, EventArgs e)
        {
            try
            {
                foreach (var item in lbx_selected.Items)
                {
                    lbx_available.Items.Add(item);
                }
                lbx_selected.Items.Clear();
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //compiles a query using fields selected and filters created, executes query and populates the results in the data grid view
        private void Search_MouseClick(object sender, EventArgs e)
        {
            try
            {
                string fields = string.Join(",", lbx_selected.Items.Cast<string>().Select(item => $"{item}"));
                string filters = string.Join(" and ", lbx_Filters.Items.Cast<string>().Select(item => $"{item}"));
                if (string.IsNullOrEmpty(fields))
                {
                    MessageBox.Show("Please select field(s) for output.");
                }
                else if (string.IsNullOrEmpty(filters))
                {
                    MessageBox.Show("Please enter a filter");
                }

                else
                {
                    string clause = string.Join(" and ", lbx_Filters.Items.Cast<string>().ToArray());
                    var client = BigQueryClient.Create("prod-edap-ws-ae");
                    var queryx = @"SELECT DISTINCT " + fields + " FROM DL_Specialty.SSOT_Drug_List_Table where " + clause;
                    var result = client.ExecuteQuery(queryx, parameters: null);

                    System.Data.DataTable dataTable = new System.Data.DataTable();
                    foreach (var field in result.Schema.Fields)
                    {
                        dataTable.Columns.Add(field.Name, typeof(string));
                    }

                    foreach (BigQueryRow row in result)
                    {
                        var rowData = new object[result.Schema.Fields.Count];

                        for (int i = 0; i < result.Schema.Fields.Count; i++)
                        {
                            if (row[i] is DateTime dateValue)
                            {
                                rowData[i] = dateValue.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                rowData[i] = row[i];
                            }
                        }

                        dataTable.Rows.Add(rowData);
                    }


                    dgv_Results.DataSource = dataTable;
                    int count = dgv_Results.Rows.Count;
                    lbl_RecordCount.Text = "Record Count: " + count.ToString();

                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //auto adjusts width of the dropdown box to the width of the widest value
        private void cbx_Field_Enter(object sender, EventArgs e)
        {
            try
            {
                int width = cbx_Field.DropDownWidth;
                Graphics g = cbx_Field.CreateGraphics();
                System.Drawing.Font font = cbx_Field.Font;
                int vertScrollBarWidth = (cbx_Field.Items.Count > cbx_Field.MaxDropDownItems)
                    ? SystemInformation.VerticalScrollBarWidth : 0;

                foreach (string s in cbx_Field.Items)
                {
                    int newWidth = (int)g.MeasureString(s, font).Width + vertScrollBarWidth;
                    width = Math.Max(width, newWidth);
                }

                cbx_Field.DropDownWidth = width;
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //auto adjusts width of the dropdown box to the width of the widest value
        private void cbxOperator_Enter(object sender, EventArgs e)
        {
            try
            {
                int width = cbx_Operator.DropDownWidth;
                Graphics g = cbx_Operator.CreateGraphics();
                System.Drawing.Font font = cbx_Operator.Font;
                int vertScrollBarWidth = (cbx_Operator.Items.Count > cbx_Operator.MaxDropDownItems)
                    ? SystemInformation.VerticalScrollBarWidth : 0;

                foreach (string s in cbx_Operator.Items)
                {
                    int newWidth = (int)g.MeasureString(s, font).Width + vertScrollBarWidth;
                    width = Math.Max(width, newWidth);
                }

                cbx_Operator.DropDownWidth = width;
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        // combines the selected field, operator, and value into a filter and adds to the filter list box
        private void btn_AddFilter_MouseClick(object sender, EventArgs e)
        {
            try
            {
                if (cbx_Field.SelectedIndex == -1)
                {
                    MessageBox.Show("Field must be selected for filter.");
                }
                else if (cbx_Operator.SelectedIndex == -1)
                {
                    MessageBox.Show("Operator must be selected for filter.");
                }
                else
                {
                    string field = cbx_Field.SelectedItem.ToString();
                    string[] fieldparts = field.Split('|');
                    field = fieldparts[0];
                    string fieldtype = fieldparts[1];
                    string setOperator = "";
                    string setValue = "";
                    string setValue2 = "";
                    string filter = "";
                    if (cbx_Operator.SelectedItem.ToString() == "Equal to")
                    {
                        setOperator = "=";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Not equal to")
                    {
                        setOperator = "!=";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Less than")
                    {
                        setOperator = "<";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Less than or equal to")
                    {
                        setOperator = "<=";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Greater than")
                    {
                        setOperator = ">";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Greater than or equal to")
                    {
                        setOperator = ">=";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Between")
                    {
                        setOperator = "between";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                            setValue2 = txt_Values2.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                            setValue2 = "'" + txt_Values2.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper() + " and " + setValue2.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Not between")
                    {
                        setOperator = "not between";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = txt_Values.Text.ToString();
                            setValue2 = txt_Values2.Text.ToString();
                        }
                        else
                        {
                            setValue = "'" + txt_Values.Text.ToString() + "'";
                            setValue2 = "'" + txt_Values2.Text.ToString() + "'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper() + " and " + setValue2.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Contains")
                    {
                        setOperator = "like";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = "%" + txt_Values.Text.ToString() + "%";
                        }
                        else
                        {
                            setValue = "'%" + txt_Values.Text.ToString() + "%'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Does not contain")
                    {
                        setOperator = "not like";
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = "%" + txt_Values.Text.ToString() + "%";
                        }
                        else
                        {
                            setValue = "'%" + txt_Values.Text.ToString() + "%'";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Contains any in a list")
                    {
                        string[] values = txt_Values.Text.Split(',');
                        setValue = string.Join("|", values.Select(x => $"{x.Trim()}"));
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            filter = "REGEXP_CONTAINS (" + field + ", " + setValue.ToUpper() + ")";
                        }
                        else
                        {
                            filter = "REGEXP_CONTAINS (" + field + ", '" + setValue.ToUpper() + "')";
                        }
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "In a list")
                    {
                        setOperator = "in";
                        string[] values = txt_Values.Text.Split(',');
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = string.Join(",", values.Select(x => $"{x.Trim()}"));
                            setValue = "(" + setValue + ")";
                        }
                        else
                        {
                            setValue = string.Join(",", values.Select(x => $"'{x.Trim()}'"));
                            setValue = "(" + setValue + ")";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    else if (cbx_Operator.SelectedItem.ToString() == "Not in a list")
                    {
                        setOperator = "not in";
                        string[] values = txt_Values.Text.Split(',');
                        if (fieldtype == "NUMERIC" || fieldtype == "INT64" || fieldtype == "FLOAT64")
                        {
                            setValue = string.Join(",", values.Select(x => $"{x.Trim()}"));
                            setValue = "(" + setValue + ")";
                        }
                        else
                        {
                            setValue = string.Join(",", values.Select(x => $"'{x.Trim()}'"));
                            setValue = "(" + setValue + ")";
                        }
                        filter = field + " " + setOperator + " " + setValue.ToUpper();
                    }
                    lbx_Filters.Items.Add(filter);
                    cbx_Field.SelectedIndex = -1;
                    cbx_Operator.SelectedIndex = -1;
                    txt_Values.Text = "";
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //removes selected filters
        private void btn_RemoveFilter_Click(object sender, EventArgs e)
        {
            try
            {
                while (lbx_Filters.SelectedItems.Count > 0)
                {
                    lbx_Filters.Items.Remove(lbx_Filters.SelectedItems[0]);
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //removes all filters
        private void btn_ClearFilter_MouseClick(object sender, EventArgs e)
        {
            try
            {
                lbx_Filters.Items.Clear();
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        //if the operator selected is between or not between, a second box becomes visible
        private void cbx_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_Operator.SelectedIndex == -1)
            {
                txt_Values2.Visible = false;
            }
            else if (cbx_Operator.SelectedItem.ToString() == "Between" || cbx_Operator.SelectedItem.ToString() == "Not between")
            {
                txt_Values2.Visible = true;
            }
            else
            {
                txt_Values2.Visible = false;
            }
        }
        //dialog box appears which allows the user to select location and file name
        private void btn_Export_MouseClick(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportToCSV(sfd.FileName);
            }
        }
        //code to export query results
        private void ExportToCSV(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
                {
                    // Write the headers without quotes
                    for (int i = 0; i < dgv_Results.Columns.Count; i++)
                    {
                        csv.WriteField(dgv_Results.Columns[i].HeaderText);
                    }
                    csv.NextRecord();

                    // Write the data with quotes to preserve leading zeros
                    for (int i = 0; i < dgv_Results.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv_Results.Columns.Count; j++)
                        {
                            var cellValue = dgv_Results.Rows[i].Cells[j].Value;
                            if (cellValue != null)
                            {
                                string cellText = cellValue is DateTime dateValue
                                    ? dateValue.ToString("M/d/yyyy", CultureInfo.InvariantCulture)
                                    : cellValue.ToString();

                                csv.WriteField("=\"" + cellText.Replace("\"", "\"\"") + "\"");
                            }
                        }
                        csv.NextRecord();
                    }
                }
                MessageBox.Show("Exported successfully!", "Export to CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Export to CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //hides the pipe and everything after as well as giving the _ the appearance of a space (so Generic_Name | STRING is just displayed as Generic Name)
        private void cbx_Field_Format(object sender, ListControlConvertEventArgs e)
        {
            string text = e.ListItem.ToString();
            int index = text.IndexOf("|");
            if (index >= 0)
            {
                text = text.Substring(0, index);
            }
            e.Value = text;
            e.Value = e.Value.ToString().Replace("_", " ");
        }
        //hides the pipe and everything after as well as giving the _ the appearance of a space (so Generic_Name | STRING is just displayed as Generic Name)
        private void lbx_available_Format(object sender, ListControlConvertEventArgs e)
        {
            e.Value = e.Value.ToString().Replace("_", " ");
        }

        private void lbx_selected_Format(object sender, ListControlConvertEventArgs e)
        {
            e.Value = e.Value.ToString().Replace("_", " ");
        }
        //Displays the number of records returned when the query is executed
        private void lbl_RecordCount_TextChanged(object sender, EventArgs e)
        {
            int newHeight = TextRenderer.MeasureText(lbl_RecordCount.Text, lbl_RecordCount.Font).Height + 5;
            int newWidth = TextRenderer.MeasureText(lbl_RecordCount.Text, lbl_RecordCount.Font).Width + 5;
            lbl_RecordCount.Size = new System.Drawing.Size(newWidth, newHeight);
        }
        //function to round the corners
        private void SetRoundedCorners1(System.Windows.Forms.Button button, int radius, int borderWidth)
        {
            System.Drawing.Rectangle rect = new System.Drawing.Rectangle(0, 0, button.Width, button.Height);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X + rect.Width - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90); //tr
            path.AddArc(rect.X + rect.Width - radius * 2, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 0, 90); //br
            path.AddArc(rect.X, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 90, 90); //bl
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90); //tl
            path.CloseFigure();

            button.Region = new Region(path);
        }

        private void txt_Values_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_AddFilter_MouseClick(sender, e);
            }
        }

        private void txt_Values2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_AddFilter_MouseClick(sender, e);
            }
        }

        private void btn_Add_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Add_MouseClick(sender, e);
            }
        }

        private void btn_Add_all_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Add_all_MouseClick(sender, e);
            }
        }

        private void btn_Remove_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Remove_MouseClick(sender, e);
            }
        }

        private void btn_Remove_all_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Remove_all_MouseClick(sender, e);
            }
        }

        private void btn_AddFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_AddFilter_MouseClick(sender, e);
            }
        }

        private void btn_ClearFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_ClearFilter_MouseClick(sender, e);
            }
        }

        private void btn_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Search_MouseClick(sender, e);
            }
        }

        private void btn_Export_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_Export_MouseClick(sender, e);
            }
        }
        //Saves search criteria to BigQuery table DL_Specialty.SSOT_User_Saved_Search
        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                using (QueryNameDialog dialog = new QueryNameDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string queryName = dialog.QueryName;
                        string Description = dialog.Description;

                        // Check for empty or invalid input
                        if (string.IsNullOrEmpty(queryName))
                        {
                            MessageBox.Show("Please enter a valid query name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string currentDate = DateTime.Today.ToString("M/d/yyyy");

                        // Get the selected items from the listboxes
                        //List<string> availableItems = GetItems(lbx_available);
                        List<string> selectedItems = GetItems(lbx_selected);
                        List<string> filterItems = GetItems(lbx_Filters);

                        // Insert data into BigQuery
                        InsertDataIntoBigQuery("DL_Specialty", "SSOT_User_Saved_Search", currentUser, queryName, selectedItems, filterItems, currentDate, Description);
                        // Populate the DataGridView with saved queries
                        FetchSavedQueriesForSelectedUser(currentUser);
                        // Fill Dropdown box with User list to filter saved queries, and default select current user
                        cbx_Users.SelectedItem = currentUser;
                        MessageBox.Show("Search saved successfull!", "Save Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Save Search", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private List<string> GetItems(System.Windows.Forms.ListBox listBox)
        {
            List<string> items = new List<string>();
            foreach (string item in listBox.Items)
            {
                items.Add(item.ToString());
            }
            return items;
        }
        private void InsertDataIntoBigQuery(string datasetId, string tableId, string currentUser, string queryName, List<string> selectedItems, List<string> filterItems, string currentDate, string Description)
        {
            var tableReference = new TableReference()
            {
                DatasetId = datasetId,
                TableId = tableId,
                ProjectId = "prod-edap-ws-ae"
            };

            BigQueryInsertRow row = new BigQueryInsertRow
            {
                { "QueryName", queryName },
                { "User", currentUser }, // Replace with actual user ID
                { "selected", string.Join(",", selectedItems) },
                { "filters", string.Join(",", filterItems) },
                { "DateAdded", currentDate },
                { "Description", Description }
            };

            var rowList = new List<BigQueryInsertRow> { row };
            _bigQueryClient.InsertRows(tableReference, rowList);
        }

        private void FetchSavedQueries()
        {
            string query = $"SELECT QueryName as SearchName, Description, DateAdded, User, Selected, Filters, id FROM DL_Specialty.SSOT_User_Saved_Search order by 1";
            var client = BigQueryClient.Create("prod-edap-ws-ae");
            var result = client.ExecuteQuery(query, parameters: null);

            System.Data.DataTable dataTable = new System.Data.DataTable();
            foreach (var field in result.Schema.Fields)
            {
                dataTable.Columns.Add(field.Name);
            }
            foreach (BigQueryRow row in result)
            {
                var rowData = new object[result.Schema.Fields.Count];
                for (int i = 0; i < result.Schema.Fields.Count; i++)
                {
                    rowData[i] = row[i];
                }
                dataTable.Rows.Add(rowData);
            }

            dgv_SavedSearch.DataSource = dataTable;
            dgv_SavedSearch.AutoResizeColumn(0, DataGridViewAutoSizeColumnMode.AllCells);
        }
        private void dgv_SavedSearch_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_SavedSearch.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgv_SavedSearch.SelectedRows[0];

                //string availableItemsString = selectedRow.Cells["Available"].Value.ToString();
                string selectedItemsString = selectedRow.Cells["Selected"].Value.ToString();
                string filterItemsString = selectedRow.Cells["Filters"].Value.ToString();

                //List<string> availableItems = availableItemsString.Split(',').ToList();
                List<string> selectedItems = selectedItemsString.Split(',').ToList();
                List<string> filterItems = filterItemsString.Split(',').ToList();

                // Clear existing items and populate the listboxes
                //lbx_available.Items.Clear();
                Remove_all_MouseClick(sender, e);
                lbx_Filters.Items.Clear();

                //lbx_available.Items.AddRange(availableItems.ToArray());
                foreach (string selectedItem in selectedItems)
                {
                    lbx_available.Items.Remove(selectedItem);
                    lbx_selected.Items.Add(selectedItem);
                }

                lbx_Filters.Items.AddRange(filterItems.ToArray());
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dgv_SavedSearch.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgv_SavedSearch.SelectedRows[0];
                string id = selectedRow.Cells["id"].Value.ToString();
                string user = selectedRow.Cells["User"].Value.ToString();

                if ( user == currentUser )
                {
                    DeleteSavedQueryByID(id);
                    FetchSavedQueriesForSelectedUser(currentUser);
                    // Fill Dropdown box with User list to filter saved queries, and default select current user
                    cbx_Users.SelectedItem = currentUser;
                }
                else
                {
                    MessageBox.Show("You can only delete a search you saved.", "Unauthorized Deletion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                
            }
        }
        private void DeleteSavedQueryByID(string id)
        {
            try
            {
                string query = $"DELETE FROM DL_Specialty.SSOT_User_Saved_Search Where id = '{id}'";
                //Console.WriteLine(query);
                var client = BigQueryClient.Create("prod-edap-ws-ae");
                var parameters = new BigQueryParameter[]
                {
                new BigQueryParameter("id", BigQueryDbType.String, id)
                };

                BigQueryJob job = client.CreateQueryJob(query, parameters: parameters);
                //Job.PollUntilCompleted();
                MessageBox.Show("Deleted successfully!", "Successful deletion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FetchSavedQueriesForSelectedUser(currentUser);
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        private void cbx_Users_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedUser = cbx_Users.SelectedItem.ToString();

            if (selectedUser == "All")
            {
                // Display all saved queries in the DataGridView
                FetchSavedQueries();
            }
            else
            {
                // Display queries belonging to the selected user
                FetchSavedQueriesForSelectedUser(selectedUser);
            }
        }
        private void PopulateComboBoxWithUsers()
        {
            cbx_Users.Items.Clear();
            cbx_Users.Items.Add("All");

            // Fetch distinct users from the table and populate the combo box
            List<string> distinctUsers = FetchDistinctUsersFromTable();
            cbx_Users.Items.AddRange(distinctUsers.ToArray());
        }

        private List<string> FetchDistinctUsersFromTable()
        {
            List<string> distinctUsers = new List<string>();

            string query = $"SELECT Distinct User FROM DL_Specialty.SSOT_User_Saved_Search";
            var client = BigQueryClient.Create("prod-edap-ws-ae");
            var result = client.ExecuteQuery(query, parameters: null);

           foreach (BigQueryRow row in result)
            {
                string user = row["User"].ToString();
                distinctUsers.Add(user);
            }

            return distinctUsers;
        }
        private void FetchSavedQueriesForSelectedUser(string selectedUser)
        {
            string query = $"SELECT QueryName as SearchName, Description, DateAdded, User, Selected, Filters, DateAdded, id FROM DL_Specialty.SSOT_User_Saved_Search where User = '{selectedUser}'";
            var client = BigQueryClient.Create("prod-edap-ws-ae");
            var result = client.ExecuteQuery(query, parameters: null);

            System.Data.DataTable dataTable = new System.Data.DataTable();
            foreach (var field in result.Schema.Fields)
            {
                dataTable.Columns.Add(field.Name);
            }
            foreach (BigQueryRow row in result)
            {
                var rowData = new object[result.Schema.Fields.Count];
                for (int i = 0; i < result.Schema.Fields.Count; i++)
                {
                    rowData[i] = row[i];
                }
                dataTable.Rows.Add(rowData);
            }

            dgv_SavedSearch.DataSource = dataTable;
        }
        // draws lines just to separate different parts of the form
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Black, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, 223);
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Black, 4))
            {
                e.Graphics.DrawLine(pen, 0, 0, 0, 261);
            }
        }

        private async void btn_Refresh_Click(object sender, EventArgs e)
        {
            Remove_all_MouseClick(sender, e);
            btn_ClearFilter_MouseClick(sender, e);
            lbx_available.Items.Clear();
            try
            {
                _bigQueryClient = BigQueryClient.Create("prod-edap-ws-ae");
                //Load the icon from an .ico file
                Icon appIcon = new Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
                // set the application icon
                this.Icon = appIcon;
                // branded banner
                this.BackgroundImage = Image.FromFile("J:\\Public\\Queryable\\Admin Files\\Drug List Tool Header light.jpg");
                this.BackgroundImageLayout = ImageLayout.None;                                      
                                                                           var client = BigQueryClient.Create("prod-edap-ws-ae");
                var queryx = @"SELECT Column_Name,concat(Column_Name,'|',data_type) as Column_Name2 FROM DL_Specialty.INFORMATION_SCHEMA.COLUMNS WHERE table_name = 'SSOT_Drug_List_Table'";
                var result = await client.ExecuteQueryAsync(queryx, parameters: null);

                foreach (BigQueryRow row in result)
                {
                    var item = $"{row["Column_Name"]}";
                    lbx_available.Items.Add(item);
                }
                foreach (BigQueryRow row in result)
                {
                    var item = $"{row["Column_Name2"]}";
                    cbx_Field.Items.Add(item);
                }
                // Populate the DataGridView with saved queries
                FetchSavedQueriesForSelectedUser(currentUser);
                // Fill Dropdown box with User list to filter saved queries, and default select current user
                PopulateComboBoxWithUsers();
                cbx_Users.SelectedItem = currentUser;
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }
        // rearrange selected fields in desired order
        private void MoveSelectedItemUp()
        {
            if (lbx_selected.SelectedIndex > 0)
            {
                int selectedIndex = lbx_selected.SelectedIndex;
                object selectedItem = lbx_selected.SelectedItem;

                lbx_selected.Items.RemoveAt(selectedIndex);
                lbx_selected.Items.Insert(selectedIndex - 1, selectedItem);

                lbx_selected.SelectedIndex = selectedIndex - 1;
            }
        }

        private void MoveSelectedItemDown()
        {
            if (lbx_selected.SelectedIndex != -1 && lbx_selected.SelectedIndex < lbx_selected.Items.Count - 1)
            {
                int selectedIndex = lbx_selected.SelectedIndex;
                object selectedItem = lbx_selected.SelectedItem;

                lbx_selected.Items.RemoveAt(selectedIndex);
                lbx_selected.Items.Insert(selectedIndex + 1, selectedItem);

                lbx_selected.SelectedIndex = selectedIndex + 1;
            }
        }

        private void btn_Up_Click(object sender, EventArgs e)
        {
            MoveSelectedItemUp();
        }

        private void btn_Down_Click(object sender, EventArgs e)
        {
            MoveSelectedItemDown();
        }

        private void btn_UpAll_Click(object sender, EventArgs e)
        {
            while (lbx_selected.SelectedIndex > 0)
            {
                MoveSelectedItemUp();
            }
        }

        private void btn_DownAll_Click(object sender, EventArgs e)
        {
            while (lbx_selected.SelectedIndex != -1 && lbx_selected.SelectedIndex < lbx_selected.Items.Count - 1)
            {
                MoveSelectedItemDown();
            }
        }

        private void linkDesc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formDesc formDesc = new formDesc();
            formDesc.ShowDialog();
            this.Show();
        }
    }
}

