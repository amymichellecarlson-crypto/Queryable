namespace Queryable
{
    partial class formDesc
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
            this.dgvDesc = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesc)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDesc
            // 
            this.dgvDesc.AllowUserToAddRows = false;
            this.dgvDesc.AllowUserToDeleteRows = false;
            this.dgvDesc.AllowUserToOrderColumns = true;
            this.dgvDesc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDesc.Location = new System.Drawing.Point(12, 12);
            this.dgvDesc.Name = "dgvDesc";
            this.dgvDesc.RowHeadersVisible = false;
            this.dgvDesc.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDesc.Size = new System.Drawing.Size(1083, 426);
            this.dgvDesc.TabIndex = 0;
            // 
            // formDesc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 449);
            this.Controls.Add(this.dgvDesc);
            this.Name = "formDesc";
            this.Text = "Field Descriptions";
            this.Load += new System.EventHandler(this.formDesc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDesc;
    }
}