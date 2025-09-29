using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Google.Cloud.BigQuery.V2;
using Google.Cloud.Storage.V1;
using System.Data;
using OfficeOpenXml;
using System.Drawing;
using System.Text;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using System.Drawing.Drawing2D;

namespace Queryable
{
    public partial class SaveOn : Form
    {
        private BigQueryClient _bigQueryClient;
        private StorageClient _storageClient;

        public SaveOn()
        {
            InitializeComponent();

            SetRoundedCorners(btn_SelectFile, 12, 2);
            SetRoundedCorners(btn_UploadFile, 12, 2);
            SetRoundedCorners(btn_RunData, 12, 2);
            SetRoundedCorners(btn_RollUp, 12, 2);
            SetRoundedCorners(btn_ExportData, 12, 2);
            SetRoundedCorners(btn_ExportRollUp, 12, 2);

            //Load the icon from an .ico file
            Icon appIcon = new Icon("J:\\Public\\Queryable\\Admin Files\\ApplicationIcon.ico");
            // set the application icon
            this.Icon = appIcon;
            // branded banner
            this.BackgroundImage = Image.FromFile("J:\\Public\\Queryable\\Admin Files\\Drug List Tool Header light.jpg");
            this.BackgroundImageLayout = ImageLayout.None;

            txt_filePath.AllowDrop = true;
            txt_filePath.DragEnter += txt_filePath_DragEnter;
            txt_filePath.DragDrop += txt_filePath_DragDrop;

            string userID = Environment.UserName;
            string formName = this.Name;
            Logger.Log(userID, formName);

            // Initialize Google Cloud clients here
            _bigQueryClient = BigQueryClient.Create("prod-edap-ws-ae");
            _storageClient = StorageClient.Create();
        }

        private void btn_SelectFile_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Excel Files|*.xls;*.xlsx";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string excelFilePath = openFileDialog.FileName;
                    txt_filePath.Text = excelFilePath.ToString();

                    LoadDataTable();
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        private void LoadDataTable()
        {
            try
            {
                string excelFilePath = txt_filePath.Text;
                DataTable dt = new DataTable();

                using (ExcelPackage package = new ExcelPackage(new FileInfo(excelFilePath)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                    for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Text);
                    }
                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        DataRow newRow = dt.NewRow();

                        for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                        {
                            string cellValue = worksheet.Cells[row, col].Text;

                            if (IsNumericColumn(dt.Columns[col - 1]))
                            {
                                double numericValue;
                                if (double.TryParse(cellValue, out numericValue))
                                {
                                    newRow[col - 1] = numericValue;
                                }
                                else
                                {
                                    newRow[col - 1] = DBNull.Value;
                                }
                            }
                            else
                            {
                                newRow[col - 1] = cellValue;
                            }
                        }
                        dt.Rows.Add(newRow);
                    }
                }
                dt.Columns.Add("FILE_DATE", typeof(string));
                dt.Columns.Add("Date_Added", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    string fileDate = ExtractFileDate(excelFilePath);
                    string dateSBM = row["DATESBM"].ToString();
                    string dteFILLED = row["DTEFILLED"].ToString();
                    string prCdlDate = row["PR_CDL_DATE"].ToString();
                    //string daysSupply = row["DAYSSUPPLY"].ToString();
                    DateTime filedateValue = DateTime.ParseExact(fileDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime dateSBMValue = DateTime.ParseExact(dateSBM, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime dteFILLEDValue = DateTime.ParseExact(dteFILLED, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime prCdlDateValue = DateTime.ParseExact(prCdlDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    row["FILE_DATE"] = filedateValue.ToString("yyyy-MM-dd");
                    row["DATESBM"] = dateSBMValue.ToString("yyyy-MM-dd");
                    row["DTEFILLED"] = dteFILLEDValue.ToString("yyyy-MM-dd");
                    row["PR_CDL_DATE"] = dteFILLEDValue.ToString("yyyy-MM-dd");
                    row["Date_Added"] = DateTime.Today.ToString("yyyy-MM-dd");
                    //row["DAYSSUPPLY"] = daysSupply.
                }
                dgv_fileLoad.DataSource = dt;
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        // Function to check if a DataColumn is numeric
        private bool IsNumericColumn(DataColumn column)
        {
            Type dataType = column.DataType;
            return dataType == typeof(int) || dataType == typeof(double) || dataType == typeof(float) || dataType == typeof(decimal);
        }

        // Implement a function to extract the File_Date from the file path
        private string ExtractFileDate(string filePath)
        {
            // Parse the date from the file path (modify as needed)
            string[] pathParts = filePath.Split('/');
            string fileName = pathParts[pathParts.Length - 1];
            string datePart = fileName.Split('_')[3]; // Assuming the date is in the 4th part

            // You may need to validate the date format and convert it to the desired format
            return datePart;
        }
        private void btn_UploadFile_Click(object sender, EventArgs e)
        {
            try
            {
                // Google Cloud project ID, dataset, and table name
                string projectId = "prod-edap-ws-ae";
                string datasetId = "DL_Specialty";
                string tableId = "SaveOn_Billing_Validation_Table";

                // Initialize a BigQuery client
                BigQueryClient client = BigQueryClient.Create(projectId);

                // Create a DataTable to hold the data from the DataGridView
                DataTable dt = (DataTable)dgv_fileLoad.DataSource;
                int recordcount = dt.Rows.Count;

                // Get the FILE_DATE from the first row (assuming FILE_DATE is the same for all rows)
                string fileDate = dt.Rows.Count > 0 ? dt.Rows[0]["FILE_DATE"].ToString() : string.Empty;

                // Check if the FILE_DATE already exists in the BigQuery table
                if (DoesFileDateExistInBigQuery(client, datasetId, tableId, fileDate))
                {
                    MessageBox.Show("A file for this date has already been loaded.");
                }
                else
                {
                    // Load data into BigQuery table
                    InsertRows(client, datasetId, tableId, dt);
                    MessageBox.Show($"{recordcount} records loaded successfully");
                }
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        private void InsertRows(BigQueryClient client, string datasetId, string tableId, DataTable dt)
        {
            var rowsToInsert = dt.Rows.Cast<DataRow>()
                .Select(row => new BigQueryInsertRow
                {
                    { "RXCLAIMNBR", row["RXCLAIMNBR"] },
                    { "CLMSEQNBR", row["CLMSEQNBR"] },
                    { "CLAIMSTS", row["CLAIMSTS"] },
                    { "CARRIERID", row["CARRIERID"] },
                    { "ACCOUNTID", row["ACCOUNTID"] },
                    { "GROUPID", row["GROUPID"] },
                    { "MEMBERID", row["MEMBERID"] },
                    { "DTEFILLED", row["DTEFILLED"] },
                    { "DATESBM", row["DATESBM"] },
                    { "GPINUMBER", row["GPINUMBER"] },
                    { "PRODTYPCDE", row["PRODTYPCDE"] },
                    { "PRODUCTID", row["PRODUCTID"] },
                    { "LABELNAME", row["LABELNAME"] },
                    { "DAYSSUPPLY", row["DAYSSUPPLY"] },
                    { "THRP_AHFS", row["THRP AHFS"] },
                    { "THRP1", row["THRP1"] },
                    { "THRP2", row["THRP2"] },
                    { "THRP3", row["THRP3"] },
                    { "GROSS_COST", row["GROSS_COST"] },
                    { "CLTPATPAY", row["CLTPATPAY"] },
                    { "TERTIARY_AMOUNT", row["TERTIARY_AMOUNT"] },
                    { "PARTICIPANT_SAVINGS", row["PARTICIPANT_SAVINGS"] },
                    { "SOSP_GROSS_SAVINGS", row["SOSP_GROSS_SAVINGS"] },
                    { "SOSP_ELIG_MBR_COUNT", row["SOSP_ELIG_MBR_COUNT"] },
                    { "PR_SOSP_ALLOC", row["PR_SOSP_ALLOC"] },
                    { "PR_ADMIN_DUE", row["PR_ADMIN_DUE"] },
                    { "TOT_PR_AMT_DUE", row["TOT_PR_AMT_DUE"] },
                    { "PR_CDL_DATE", row["PR_CDL_DATE"] },
                    { "FILE_DATE", row["FILE_DATE"] },
                    { "Date_Added", Convert.ToDateTime(row["Date_Added"]).ToString("yyyy-MM-dd") }
                });

            var table = client.GetTable(datasetId, tableId);

            var rowsToInsertList = rowsToInsert.ToList();

            table.InsertRows(rowsToInsert);
        }

        // Function to check if FILE_DATE exists in the BigQuery table
        private bool DoesFileDateExistInBigQuery(BigQueryClient client, string datasetId, string tableId, string fileDate)
        {
            BigQueryTable table = client.GetTable(datasetId, tableId);

            // Construct a SQL query to check if the FILE_DATE exists in the table
            string query = $"SELECT DISTINCT FILE_DATE FROM `{table.FullyQualifiedId}` WHERE FILE_DATE = '{fileDate}'";
            BigQueryParameter parameter = new BigQueryParameter("fileDate", BigQueryDbType.String, fileDate);

            var queryJobOptions = new QueryOptions { ParameterMode = BigQueryParameterMode.Named };
            var queryJob = client.CreateQueryJob(query, new[] { parameter }, queryJobOptions);
            queryJob.PollUntilCompleted();

            var result = client.GetQueryResults(queryJob.Reference);
            return result.TotalRows > 0;
        }

        private void txt_filePath_Leave(object sender, EventArgs e)
        {
            LoadDataTable();
        }
        private void txt_filePath_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }
        private void txt_filePath_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    txt_filePath.Text = files[0];
                    LoadDataTable();
                }
            }
        }

        private void btn_RollUp_Click(object sender, EventArgs e)
        {
            try
            {
                var client = BigQueryClient.Create("prod-edap-ws-ae");
                var query = "with SO as (SELECT RXCLAIMNBR, Count(RXCLAIMNBR) as Count_Of_Records, Sum(GROSS_COST) as Total_Gross_Cost, Sum(CLTPATPAY) as Total_Client_Patient_Pay, Sum(TERTIARY_AMOUNT) as Total_Tertiary_Amount, Sum(PARTICIPANT_SAVINGS) as Total_Participant_Savings, Sum(SOSP_GROSS_SAVINGS) as Total_SOSP_Gross_Savings, Sum(PR_ADMIN_DUE) as Total_PR_Admin_Due, Sum(TOT_PR_AMT_DUE) as Total_PR_Amount_Due\r\nFROM `prod-edap-ws-ae.DL_Specialty.SaveOn_Billing_Validation_View` So\r\ngroup by 1),\r\nSoSum as (SELECT Distinct RXCLAIMNBR,DTEFILLED as Invoice_Date_Filled,CARRIERID,ACCOUNTID,GROUPID,MEMBERID,GPINUMBER,PRODTYPCDE,PRODUCTID,LABELNAME,THRP_AHFS \r\n      FROM `prod-edap-ws-ae.DL_Specialty.SaveOn_Billing_Validation_View` sbv\r\n      Join (SELECT Max(FILE_DATE) as FILE_DATE FROM `prod-edap-ws-ae.DL_Specialty.SaveOn_Billing_Validation_View`) maxsbv on sbv.FILE_DATE = maxsbv.FILE_DATE) SELECT SoSum.RXCLAIMNBR, SoSum.Invoice_Date_Filled, SoSum.CARRIERID, SoSum.ACCOUNTID, SoSum.GROUPID, SoSum.MEMBERID, SoSum.GPINUMBER, SoSum.PRODTYPCDE, SoSum.PRODUCTID, SoSum.LABELNAME, SoSum.THRP_AHFS, SO.Count_Of_Records, SO.Total_Gross_Cost, SO.Total_Client_Patient_Pay, SO.Total_Tertiary_Amount, SO.Total_Participant_Savings, SO.Total_SOSP_Gross_Savings, SO.Total_PR_Admin_Due, SO.Total_PR_Amount_Due from SO   join SoSum on SO.RXCLAIMNBR = SoSum.RXCLAIMNBR";
                var result = client.ExecuteQuery(query, parameters: null);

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
                dgv_RollUp.DataSource = dataTable;
                int count = dgv_RollUp.Rows.Count;
                lbl_RecordsRollUp.Text = "Records: " + count.ToString();
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        private void btn_RunData_Click(object sender, EventArgs e)
        {
            try
            {
                var client = BigQueryClient.Create("prod-edap-ws-ae");
                var query = "select * FROM `prod-edap-ws-ae.DL_Specialty.SaveOn_Billing_Validation_View`";
                var result = client.ExecuteQuery(query, parameters: null);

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

                dgv_DataTab.DataSource = dataTable;
                int count = dgv_DataTab.Rows.Count;
                lbl_RecordsData.Text = "Records: " + count.ToString();
            }
            catch (Exception ex)
            {
                Program.Logger.Error(ex);
                MessageBox.Show("An error has occurred please try again. If the problem persists, please email kevin.senn@primetherapeutics.com");
            }
        }

        private void btn_ExportData_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataToCSV(sfd.FileName);
            }
        }
        //code to export query results
        private void ExportDataToCSV(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
                {
                    // Write the headers without quotes
                    for (int i = 0; i < dgv_DataTab.Columns.Count; i++)
                    {
                        csv.WriteField(dgv_DataTab.Columns[i].HeaderText);
                    }
                    csv.NextRecord();

                    // Write the data with quotes to preserve leading zeros
                    for (int i = 0; i < dgv_DataTab.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv_DataTab.Columns.Count; j++)
                        {
                            var cellValue = dgv_DataTab.Rows[i].Cells[j].Value;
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

        private void btn_ExportRollUp_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportRollUpToCSV(sfd.FileName);
            }
        }
        //code to export query results
        private void ExportRollUpToCSV(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
                {
                    // Write the headers without quotes
                    for (int i = 0; i < dgv_RollUp.Columns.Count; i++)
                    {
                        csv.WriteField(dgv_RollUp.Columns[i].HeaderText);
                    }
                    csv.NextRecord();

                    // Write the data with quotes to preserve leading zeros
                    for (int i = 0; i < dgv_RollUp.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv_RollUp.Columns.Count; j++)
                        {
                            var cellValue = dgv_RollUp.Rows[i].Cells[j].Value;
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
        private void SetRoundedCorners(System.Windows.Forms.Button button, int radius, int borderWidth)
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
    }
}
