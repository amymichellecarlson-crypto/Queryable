using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Wordprocessing;
using OfficeOpenXml;

namespace Queryable
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            //Load the icon from an .ico file
            Icon appIcon = new Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
            // set the application icon
            this.Icon = appIcon;
            // branded banner
            this.BackgroundImage = Image.FromFile("J:\\Public\\Queryable\\Admin Files\\Drug List Tool Header light.jpg");
            this.BackgroundImageLayout = ImageLayout.None;

            string userID = Environment.UserName;
            string formName = this.Name;
            Logger.Log(userID, formName);
        }
        // Displays user roles data when form loads
        private void Admin_Load(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.Commercial;
            LoadTable("J:\\Public\\Queryable\\Admin Files\\User_Roles.xlsx");
            dgv_UserRoles.Columns["UserName"].ReadOnly = false;
            dgv_UserRoles.Columns["UserID"].ReadOnly = false;
            dgv_UserRoles.Columns["Role"].ReadOnly = false;
            dgv_UserRoles.Columns["Form"].ReadOnly = false;
            dgv_UserRoles.Columns["AddDate"].ReadOnly = true;
            dgv_UserRoles.Columns["AddedBy"].ReadOnly = true;
            dgv_UserRoles.Columns["ChangeDate"].ReadOnly = true;
            dgv_UserRoles.Columns["ChangedBy"].ReadOnly = true;

            InitializeOriginalDataTableFromExcel("J:\\Public\\Queryable\\Admin Files\\User_Roles.xlsx");

            dgv_UserRoles.CellValueChanged += dgv_UserRoles_CellValueChanged;
        }

        // Reads user role data from excel
        public DataTable ReadExcelData(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                DataTable dataTable = new DataTable();

                int totalRows = worksheet.Dimension.Rows;
                int totalColumns = worksheet.Dimension.Columns;

                for (int col = 1; col <= totalColumns; col++)
                {
                    dataTable.Columns.Add(worksheet.Cells[1, col].Value.ToString());
                }

                for (int row = 2; row <= totalRows; row++)
                {
                    DataRow dataRow = dataTable.NewRow();
                    for (int col = 1; col <= totalColumns; col++)
                    {
                        dataRow[col - 1] = worksheet.Cells[row, col].Value?.ToString();
                    }
                    dataTable.Rows.Add(dataRow);
                }

                return dataTable;
            }
        }
        //Gets a list of available forms in this application
        private List<string> GetAvailableForms()
        {
            var availableForms = new List<string>();
            availableForms.Add(" ");
            foreach (var type in this.GetType().Assembly.GetTypes())
            {
                if (type.IsSubclassOf(typeof(Form)))
                {
                    availableForms.Add(type.Name);
                }
            }
            return availableForms;
        }
        //creates an 'original' data table from the excel file
        private void InitializeOriginalDataTableFromExcel(string filePath)
        {
            originalDataTable = ReadExcelData(filePath);
            DataGridViewComboBoxColumn roleColumn = new DataGridViewComboBoxColumn
            {
                Name = "Role",
                HeaderText = "Role",
                DataSource = new[] { "Admin", "User", "Guest" }
            };
            dgv_UserRoles.Columns.Remove("Role");
            dgv_UserRoles.Columns.Insert(2, roleColumn);

            DataGridViewComboBoxColumn formColumn = new DataGridViewComboBoxColumn
            {
                Name = "Form",
                HeaderText = "Form",
                DataSource = GetAvailableForms()
            };
            dgv_UserRoles.Columns.Remove("Form");
            dgv_UserRoles.Columns.Insert(3, formColumn);

            foreach (DataGridViewRow row in dgv_UserRoles.Rows)
            {
                int rowIndex = row.Index;
                DataRow dataRow = ((DataRowView)row.DataBoundItem)?.Row;

                if (dataRow != null && originalDataTable.Columns.Contains("Role"))
                {
                    string roleValue = dataRow["Role"].ToString();
                    DataGridViewComboBoxCell comboCell = (DataGridViewComboBoxCell)row.Cells["Role"];
                    comboCell.Value = roleValue;
                }

                if (dataRow != null && originalDataTable.Columns.Contains("Form"))
                {
                    string formValue = dataRow["Form"].ToString();
                    DataGridViewComboBoxCell comboCell = (DataGridViewComboBoxCell)row.Cells["Form"];
                    comboCell.Value = formValue;
                }
            }
        }
        // handles changes made to user records
        private void dgv_UserRoles_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = dgv_UserRoles.Rows[e.RowIndex];

                if (!row.IsNewRow)
                {
                    DataRow dataRow = ((DataRowView)row.DataBoundItem)?.Row;

                    if (dataRow != null && dgv_UserRoles.Columns[e.ColumnIndex].Name == "Role")
                    {
                        dataRow["Role"] = row.Cells["Role"].Value.ToString();
                    }
                    if (dataRow != null && dgv_UserRoles.Columns[e.ColumnIndex].Name == "Form")
                    {
                        dataRow["Form"] = row.Cells["Form"].Value.ToString();
                    }
                }
            }
        }
        //loads data from excel file to display in the data grid view (dgv_UserRoles)
        private void LoadTable(string filePath)
        {
            DataTable dataTable = ReadExcelData(filePath);
            dgv_UserRoles.DataSource = dataTable;
        }
        private DataTable originalDataTable;
        //Saves new records and any changes to records in the data grid view back to the excel file and refreshes the grid
        private void btn_Save_Click(object sender, EventArgs e)
        {
            // Update the original DataTable with the edited values from the DataGridView
            foreach (DataGridViewRow row in dgv_UserRoles.Rows)
            {
                // Check if the row is not a new row (DataRowView used for new rows)
                if (!row.IsNewRow)
                {
                    int rowIndex = row.Index;
                    DataRow dataRow = ((DataRowView)row.DataBoundItem).Row;
                    originalDataTable.Rows[rowIndex]["UserName"] = dataRow["UserName"];
                    originalDataTable.Rows[rowIndex]["UserID"] = dataRow["UserID"];
                    originalDataTable.Rows[rowIndex]["Role"] = dataRow["Role"];
                    originalDataTable.Rows[rowIndex]["Form"] = dataRow["Form"];

                    if (dataRow != null)
                    {
                        if (originalDataTable.Columns.Contains("AddDate"))
                        {
                            if (dataRow["AddDate"] == DBNull.Value || string.IsNullOrWhiteSpace(dataRow["AddDate"].ToString()))
                            {
                                originalDataTable.Rows[rowIndex]["AddDate"] = DateTime.Today.ToString("MM/dd/yyyy");
                            }
                        }
                        if (originalDataTable.Columns.Contains("AddedBy"))
                        {
                            if (dataRow["AddedBy"] == DBNull.Value || string.IsNullOrWhiteSpace(dataRow["AddedBy"].ToString()))
                            {
                                originalDataTable.Rows[rowIndex]["AddedBy"] = Environment.UserName;
                            }
                        }
                    }
                    originalDataTable.Rows[rowIndex]["ChangeDate"] = DateTime.Today.ToString("MM/dd/yyyy");
                    originalDataTable.Rows[rowIndex]["ChangedBy"] = Environment.UserName;

                    if (originalDataTable.Columns.Contains("Role"))
                    {
                        string roleValue = dataRow["Role"].ToString();
                        if (!string.IsNullOrWhiteSpace(roleValue) && !IsValidRole(roleValue))
                        {
                            MessageBox.Show($"Invalid Role selected in row {rowIndex + 1}.");
                            return;
                        }
                    }
                    if (originalDataTable.Columns.Contains("Form"))
                    {
                        string formValue = dataRow["Form"].ToString();
                        if (!string.IsNullOrWhiteSpace(formValue) && !IsValidForm(formValue))
                        {
                            MessageBox.Show($"Invalid Form selected in row {rowIndex + 1}.");
                            return;
                        }
                    }
                }
            }

            // Save the updated DataTable back to the Excel file
            SaveDataTableToExcel("J:\\Public\\Queryable\\Admin Files\\User_Roles.xlsx", originalDataTable);
            MessageBox.Show("Changes saved successfully!");

            this.Close();
            Admin adminForm = new Admin();
            adminForm.Show();
        }
        //verifies the value selected is one of the allowed roles
        private bool IsValidRole(string role)
        {
            string[] allowedRoles = { "Admin", "User", "Guest" };
            return allowedRoles.Contains(role);
        }
        //verifies the value selected is one of the allowed forms OR is blank
        private bool IsValidForm(string form)
        {
            List<string> allowedForms = GetAvailableForms();
            return string.IsNullOrEmpty(form) || allowedForms.Contains(form);
        }
        //function for saving the data to excel
        private void SaveDataTableToExcel(string filePath, DataTable dataTable)
        {
            FileInfo fileInfo = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                // Write the updated DataTable back to the Excel worksheet
                for (int row = 0; row < dataTable.Rows.Count; row++)
                {
                    for (int col = 0; col < dataTable.Columns.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = dataTable.Rows[row][col];
                    }
                }

                package.Save(); // Save changes to the Excel file
            }
        }
    }
}
