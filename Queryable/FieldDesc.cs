using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace Queryable
{
    public partial class formDesc : Form
    {
        public formDesc()
        {
            InitializeComponent();
        }
        private void formDesc_Load(object sender, EventArgs e)
        {
            //Load the icon from an .ico file
            System.Drawing.Icon appIcon = new System.Drawing.Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
            // set the application icon
            this.Icon = appIcon;
            // Load data from Excel file
            string excelFilePath = @"J:\Public\Queryable\Admin Files\SSOT Field Descriptions.xlsx";
            System.Data.DataTable dataTable = LoadExcelData(excelFilePath);

            // Bind data to DataGridView
            dgvDesc.DataSource = dataTable;

            // Set the WrapMode for the desired column
            dgvDesc.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;


            dgvDesc.Columns[0].DefaultCellStyle.Format = "D";
            dgvDesc.Columns[0].ValueType = typeof(int);

            // Set the row height (optional)
            dgvDesc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvDesc.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvDesc.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvDesc.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            

            //dgvDesc.SortCompare += dgvDesc_Sort;
        }
        private System.Data.DataTable LoadExcelData(string filePath)
        {
            // Initialize Excel application
            var excelApp = new Microsoft.Office.Interop.Excel.Application();
            var workbook = excelApp.Workbooks.Open(filePath);
            var worksheet = (Worksheet)workbook.Sheets[1];

            // Read data into a DataTable
            var range = worksheet.UsedRange;
            var data = range.Value;
            var dataTable = new System.Data.DataTable();

            for (int i = 1; i <= range.Columns.Count; i++)
            {
                // Assume the first column contains numeric IDs
                if (i == 1)
                    dataTable.Columns.Add("Index", typeof(int));
                else
                    dataTable.Columns.Add(data[1, i].ToString());
            }

            // Populate rows
            for (int row = 2; row <= range.Rows.Count; row++)
            {
                var newRow = dataTable.NewRow();
                for (int col = 1; col <= range.Columns.Count; col++)
                {
                    newRow[col - 1] = data[row, col];
                }
                dataTable.Rows.Add(newRow);
            }
            //for (int i = 1; i <= range.Columns.Count; i++)
            //{
            //    dataTable.Columns.Add(data[1, i].ToString());
            //}

            //for (int row = 2; row <= range.Rows.Count; row++)
            //{
            //    var newRow = dataTable.NewRow();
            //    for (int col = 1; col <= range.Columns.Count; col++)
            //    {
            //        newRow[col - 1] = data[row, col];
            //    }
            //    dataTable.Rows.Add(newRow);
            //}

            // Clean up
            workbook.Close(false);
            excelApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            return dataTable;
        }
        //private void dgvDesc_Sort(object sender, DataGridViewSortCompareEventArgs e)
        //{
        //    if (e.Column.Index == 0)
        //    {
        //        int intValue1, intValue2;
        //        if (int.TryParse(e.CellValue1.ToString(), out intValue1) && int.TryParse(e.CellValue2.ToString(), out intValue2))
        //        {
        //            e.SortResult = intValue1.CompareTo(intValue2);
        //            e.Handled = true;
        //        }
        //    }
        //}
    }
}
