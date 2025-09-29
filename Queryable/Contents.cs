using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Principal;
using System.DirectoryServices.AccountManagement;
using OfficeOpenXml;
using System.IO;
using System.Windows.Media;

namespace Queryable
{
    public partial class Contents : Form
    {
        private const string filePath = "J:\\Public\\Queryable\\Admin Files\\User_Roles.xlsx";
        public Contents()
        {
            InitializeComponent();
            //Load the icon from an .ico file
            Icon appIcon = new Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
            // set the application icon
            this.Icon = appIcon;
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.Commercial;
            // branded banner
            this.BackgroundImage = Image.FromFile("J:\\Public\\Queryable\\Admin Files\\Drug List Tool Header light.jpg");
            this.BackgroundImageLayout = ImageLayout.None;
        }
        //Checks to see if user exists and if not, adds a user record
        private void Form_Contents_Load(object sender, EventArgs e)
        {
            string userID = Environment.UserName;
            string formName = this.Name;
            Logger.Log(userID, formName);
            if (!UserExistsInExcel(userID))
            {
                AddUserToExcel(userID);
            }
        }
        //function to check to see if user exists
        private bool UserExistsInExcel(string userID)
        {
            UserRolesManager userRolesManager = new UserRolesManager();
            DataTable userRolesData = userRolesManager.ReadExcelData(filePath);
            return userRolesData.AsEnumerable().Any(row => row.Field<string>("UserID") == userID);
        }
        //function to add user to excel
        private void AddUserToExcel(string userID)
        {
            UserRolesManager userRolesManager = new UserRolesManager();
            DataTable userRolesData = userRolesManager.ReadExcelData(filePath);

            // Add a new row for the user
            DataRow newRow = userRolesData.NewRow();
            newRow["UserID"] = userID;
            newRow["Role"] = "Guest";
            newRow["AddDate"] = DateTime.Today.ToString("MM/dd/yyyy"); // Set the AddDate to today's date
            newRow["AddedBy"] = "SYSTEM";
            userRolesData.Rows.Add(newRow);

            // Save the updated data back to the Excel file
            userRolesManager.SaveUserRolesToExcel(userRolesData, filePath);
        }
        //opens SSOT form when link is clicked
        private void link_SSOT_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SSOT ssotForm = new SSOT();
            ssotForm.ShowDialog();
            this.Show();
        }
        //opens Flex Access form when link is clicked
        private void link_FlexAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FlexAccess flexAccessForm = new FlexAccess();
            flexAccessForm.ShowDialog();
            this.Show();
        }
        //opens Admin form when link is clicked
        private void link_Admin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string UserID = Environment.UserName;
            string FormName = "Admin";

            if (IsUserAuthorized(UserID, FormName, filePath))
            {
                this.Hide();
                Admin adminForm = new Admin();
                adminForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show($"You are not authorized to access {FormName}. Please email kevin.senn@primetherapeutics.com.");
            }
        }
        private void link_SaveOn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SaveOn SaveOnForm = new SaveOn();
            SaveOnForm.ShowDialog();
            this.Show();
        }
        //opens AdminLog form when link is clicked
        private void link_AdminLog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string UserID = Environment.UserName;
            string FormName = "Admin_Log";

            if (IsUserAuthorized(UserID, FormName, filePath))
            {
                this.Hide();
                Admin_Log adminlogForm = new Admin_Log();
                adminlogForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show($"You are not authorized to access {FormName}. Please email kevin.senn@primetherapeutics.com.");
            }
        }
        //public DataTable ReadExcelData(string filePath)
        //{
        //    FileInfo fileInfo = new FileInfo(filePath);

        //    using (ExcelPackage package = new ExcelPackage(fileInfo))
        //    {
        //        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
        //        DataTable dataTable = new DataTable();

        //        int totalRows = worksheet.Dimension.Rows;
        //        int totalColumns = worksheet.Dimension.Columns;

        //        for (int col = 1; col <= totalColumns; col++)
        //        {
        //            dataTable.Columns.Add(worksheet.Cells[1, col].Value.ToString());
        //        }

        //        for (int row = 2; row <= totalRows; row++)
        //        {
        //            DataRow dataRow = dataTable.NewRow();
        //            for (int col = 1; col <= totalColumns; col++)
        //            {
        //                dataRow[col - 1] = worksheet.Cells[row, col].Value?.ToString();
        //            }
        //            dataTable.Rows.Add(dataRow);
        //        }

        //        return dataTable;
        //    }
        //}

        // function to see if user has access to the form link clicked
        private bool IsUserAuthorized(string UserID, string FormName, string filePath)
        {
            UserRolesManager userRolesManager = new UserRolesManager();
            DataTable userRolesData = userRolesManager.ReadExcelData(filePath);

            bool isAdmin = userRolesData.AsEnumerable().Any(row => row.Field<string>("UserID") == UserID && row.Field<string>("Role") == "Admin");
            bool hasForm = userRolesData.AsEnumerable().Any(row => row.Field<string>("UserID") == UserID && row.Field<string>("Form") == FormName);

            return isAdmin || hasForm;
        }
    }
    //function called by IsUserAuthorized to verify user access
    public class UserRolesManager
    {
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
        //function to add users to excel file
        public void SaveUserRolesToExcel(DataTable userRolesData, string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                for (int row = 0; row < userRolesData.Rows.Count; row++)
                {
                    for (int col = 0; col < userRolesData.Columns.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = userRolesData.Rows[row][col];
                    }
                }
                package.Save(); // Save changes to the Excel file
            }
        }
    }
}
