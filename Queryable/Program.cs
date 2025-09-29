using Google.Apis.Auth.OAuth2;
using Google.Apis.Bigquery.v2.Data;
using Google.Apis.Bigquery.v2;
using Google.Apis.Services;
using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using log4net;
using System.Drawing;

namespace Queryable
{
    public class Program
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(Program));
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            log4net.Config.XmlConfigurator.Configure();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Contents());
        }
        //initializes logger for catching errors throughout the application
        public static ILog Logger
        {
            get { return _logger; }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(System.Drawing.Color.Black, 2))
            {
                e.Graphics.DrawLine(pen, 10, 10, 100, 100);
            }
        }
    }
    public static class Logger
    {
        private static readonly string logFilePath = "J:\\Public\\Queryable\\Admin Files\\user-log.txt";

        public static void Log(string userID,  string formName)
        {
            string logEntry = $"{DateTime.Now}: User {userID} opened form {formName}";

            try
            {
                using (StreamWriter sw = File.AppendText(logFilePath))
                {
                    sw.WriteLine(logEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file: {ex.Message}");
            }
        }
    }
}
