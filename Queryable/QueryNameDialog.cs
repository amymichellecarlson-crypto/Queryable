using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Queryable
{
    public partial class QueryNameDialog : Form
    {
        public string QueryName { get; private set; }
        public string Description { get; private set; }

        public QueryNameDialog()
        {
            InitializeComponent();
        }
        private void btn_OK_Click(object sender, EventArgs e)
        {
            QueryName = txt_QueryName.Text;
            Description = txt_Description.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txt_Description_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_OK_Click(sender, e);
            }
        }

        private void btn_Ok_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_OK_Click(sender, e);
            }
        }
    }
}
