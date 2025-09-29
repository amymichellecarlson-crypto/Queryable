using log4net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Queryable
{
    public partial class Admin_Log : Form
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(Admin_Log));
        private static Mutex _logFileMutex = new Mutex(); // Mutex to control access to the log file

        public Admin_Log()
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

        private void Admin_Log_Load(object sender, EventArgs e)
        {
            RefreshLog();
            RefreshUserLog();
        }
        //Displays log in box on Admin Log Form
        private void RefreshLog()
        {
            rtxt_log.Clear();

            try
            {
                string logFilePath = "J:\\Public\\Queryable\\Admin Files\\log-file.txt"; // Replace with your log file path

                _logFileMutex.WaitOne(); // Acquire the mutex before accessing the log file

                using (StreamReader reader = new StreamReader(logFilePath))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        rtxt_log.AppendText(line + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error reading log file.", ex);
                MessageBox.Show("An error occurred while reading the log file: " + ex.Message);
            }
            finally
            {
                _logFileMutex.ReleaseMutex(); // Release the mutex after accessing the log file
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshLog();
            RefreshUserLog();
        }
        private void RefreshUserLog()
        {
            rtxt_UserLog.Clear();

            try
            {
                string[] logEntries = File.ReadAllLines("J:\\Public\\Queryable\\Admin Files\\user-log.txt");
                foreach (string entry in logEntries)
                {
                    rtxt_UserLog.AppendText(entry + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                rtxt_UserLog.Text = "Error loading log: " + ex.Message;
            }
        }
    }
}
