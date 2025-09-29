namespace Queryable
{
    partial class QueryNameDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.lbl_Prompt = new System.Windows.Forms.Label();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.txt_QueryName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Enter Description";
            // 
            // txt_Description
            // 
            this.txt_Description.Location = new System.Drawing.Point(46, 116);
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new System.Drawing.Size(234, 20);
            this.txt_Description.TabIndex = 2;
            this.txt_Description.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Description_KeyDown);
            // 
            // lbl_Prompt
            // 
            this.lbl_Prompt.AutoSize = true;
            this.lbl_Prompt.Location = new System.Drawing.Point(46, 43);
            this.lbl_Prompt.Name = "lbl_Prompt";
            this.lbl_Prompt.Size = new System.Drawing.Size(100, 13);
            this.lbl_Prompt.TabIndex = 9;
            this.lbl_Prompt.Text = "Enter Search Name";
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Location = new System.Drawing.Point(46, 155);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(75, 23);
            this.btn_Cancel.TabIndex = 3;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.Location = new System.Drawing.Point(205, 155);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(75, 23);
            this.btn_Ok.TabIndex = 4;
            this.btn_Ok.Text = "Ok";
            this.btn_Ok.UseVisualStyleBackColor = true;
            this.btn_Ok.Click += new System.EventHandler(this.btn_OK_Click);
            this.btn_Ok.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_Ok_KeyDown);
            // 
            // txt_QueryName
            // 
            this.txt_QueryName.Location = new System.Drawing.Point(46, 62);
            this.txt_QueryName.Name = "txt_QueryName";
            this.txt_QueryName.Size = new System.Drawing.Size(234, 20);
            this.txt_QueryName.TabIndex = 1;
            // 
            // QueryNameDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(386, 284);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Description);
            this.Controls.Add(this.lbl_Prompt);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.txt_QueryName);
            this.Name = "QueryNameDialog";
            this.Text = "Save Search";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Description;
        private System.Windows.Forms.Label lbl_Prompt;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Ok;
        private System.Windows.Forms.TextBox txt_QueryName;
    }
}