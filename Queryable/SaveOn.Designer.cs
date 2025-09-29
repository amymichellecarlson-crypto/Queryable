namespace Queryable
{
    partial class SaveOn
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
            this.btn_SelectFile = new System.Windows.Forms.Button();
            this.txt_filePath = new System.Windows.Forms.TextBox();
            this.btn_UploadFile = new System.Windows.Forms.Button();
            this.dgv_fileLoad = new System.Windows.Forms.DataGridView();
            this.dgv_DataTab = new System.Windows.Forms.DataGridView();
            this.dgv_RollUp = new System.Windows.Forms.DataGridView();
            this.btn_RunData = new System.Windows.Forms.Button();
            this.btn_RollUp = new System.Windows.Forms.Button();
            this.lbl_RecordsData = new System.Windows.Forms.Label();
            this.lbl_RecordsRollUp = new System.Windows.Forms.Label();
            this.btn_ExportData = new System.Windows.Forms.Button();
            this.btn_ExportRollUp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fileLoad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DataTab)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_RollUp)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_SelectFile
            // 
            this.btn_SelectFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_SelectFile.FlatAppearance.BorderSize = 0;
            this.btn_SelectFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SelectFile.Location = new System.Drawing.Point(12, 176);
            this.btn_SelectFile.Name = "btn_SelectFile";
            this.btn_SelectFile.Size = new System.Drawing.Size(75, 23);
            this.btn_SelectFile.TabIndex = 0;
            this.btn_SelectFile.Text = "Select File";
            this.btn_SelectFile.UseVisualStyleBackColor = false;
            this.btn_SelectFile.Click += new System.EventHandler(this.btn_SelectFile_Click);
            // 
            // txt_filePath
            // 
            this.txt_filePath.AllowDrop = true;
            this.txt_filePath.Location = new System.Drawing.Point(12, 205);
            this.txt_filePath.Name = "txt_filePath";
            this.txt_filePath.Size = new System.Drawing.Size(359, 20);
            this.txt_filePath.TabIndex = 2;
            this.txt_filePath.DragDrop += new System.Windows.Forms.DragEventHandler(this.txt_filePath_DragDrop);
            this.txt_filePath.DragEnter += new System.Windows.Forms.DragEventHandler(this.txt_filePath_DragEnter);
            this.txt_filePath.Leave += new System.EventHandler(this.txt_filePath_Leave);
            // 
            // btn_UploadFile
            // 
            this.btn_UploadFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_UploadFile.FlatAppearance.BorderSize = 0;
            this.btn_UploadFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UploadFile.Location = new System.Drawing.Point(296, 176);
            this.btn_UploadFile.Name = "btn_UploadFile";
            this.btn_UploadFile.Size = new System.Drawing.Size(75, 23);
            this.btn_UploadFile.TabIndex = 3;
            this.btn_UploadFile.Text = "Upload File";
            this.btn_UploadFile.UseVisualStyleBackColor = false;
            this.btn_UploadFile.Click += new System.EventHandler(this.btn_UploadFile_Click);
            // 
            // dgv_fileLoad
            // 
            this.dgv_fileLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fileLoad.Location = new System.Drawing.Point(12, 12);
            this.dgv_fileLoad.Name = "dgv_fileLoad";
            this.dgv_fileLoad.Size = new System.Drawing.Size(333, 150);
            this.dgv_fileLoad.TabIndex = 4;
            this.dgv_fileLoad.Visible = false;
            // 
            // dgv_DataTab
            // 
            this.dgv_DataTab.AllowUserToAddRows = false;
            this.dgv_DataTab.AllowUserToDeleteRows = false;
            this.dgv_DataTab.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DataTab.Location = new System.Drawing.Point(13, 318);
            this.dgv_DataTab.Name = "dgv_DataTab";
            this.dgv_DataTab.Size = new System.Drawing.Size(627, 369);
            this.dgv_DataTab.TabIndex = 5;
            // 
            // dgv_RollUp
            // 
            this.dgv_RollUp.AllowUserToAddRows = false;
            this.dgv_RollUp.AllowUserToDeleteRows = false;
            this.dgv_RollUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_RollUp.Location = new System.Drawing.Point(682, 318);
            this.dgv_RollUp.Name = "dgv_RollUp";
            this.dgv_RollUp.Size = new System.Drawing.Size(627, 369);
            this.dgv_RollUp.TabIndex = 6;
            // 
            // btn_RunData
            // 
            this.btn_RunData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_RunData.FlatAppearance.BorderSize = 0;
            this.btn_RunData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RunData.Location = new System.Drawing.Point(13, 285);
            this.btn_RunData.Name = "btn_RunData";
            this.btn_RunData.Size = new System.Drawing.Size(75, 23);
            this.btn_RunData.TabIndex = 7;
            this.btn_RunData.Text = "Run Data";
            this.btn_RunData.UseVisualStyleBackColor = false;
            this.btn_RunData.Click += new System.EventHandler(this.btn_RunData_Click);
            // 
            // btn_RollUp
            // 
            this.btn_RollUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_RollUp.FlatAppearance.BorderSize = 0;
            this.btn_RollUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RollUp.Location = new System.Drawing.Point(682, 285);
            this.btn_RollUp.Name = "btn_RollUp";
            this.btn_RollUp.Size = new System.Drawing.Size(75, 23);
            this.btn_RollUp.TabIndex = 8;
            this.btn_RollUp.Text = "Run Roll Up";
            this.btn_RollUp.UseVisualStyleBackColor = false;
            this.btn_RollUp.Click += new System.EventHandler(this.btn_RollUp_Click);
            // 
            // lbl_RecordsData
            // 
            this.lbl_RecordsData.AutoSize = true;
            this.lbl_RecordsData.BackColor = System.Drawing.Color.Transparent;
            this.lbl_RecordsData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RecordsData.Location = new System.Drawing.Point(213, 290);
            this.lbl_RecordsData.Name = "lbl_RecordsData";
            this.lbl_RecordsData.Size = new System.Drawing.Size(50, 13);
            this.lbl_RecordsData.TabIndex = 25;
            this.lbl_RecordsData.Text = "Records:";
            // 
            // lbl_RecordsRollUp
            // 
            this.lbl_RecordsRollUp.AutoSize = true;
            this.lbl_RecordsRollUp.BackColor = System.Drawing.Color.Transparent;
            this.lbl_RecordsRollUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RecordsRollUp.Location = new System.Drawing.Point(892, 290);
            this.lbl_RecordsRollUp.Name = "lbl_RecordsRollUp";
            this.lbl_RecordsRollUp.Size = new System.Drawing.Size(50, 13);
            this.lbl_RecordsRollUp.TabIndex = 26;
            this.lbl_RecordsRollUp.Text = "Records:";
            // 
            // btn_ExportData
            // 
            this.btn_ExportData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_ExportData.FlatAppearance.BorderSize = 0;
            this.btn_ExportData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ExportData.Location = new System.Drawing.Point(564, 285);
            this.btn_ExportData.Name = "btn_ExportData";
            this.btn_ExportData.Size = new System.Drawing.Size(75, 23);
            this.btn_ExportData.TabIndex = 27;
            this.btn_ExportData.Text = "Export Data";
            this.btn_ExportData.UseVisualStyleBackColor = false;
            this.btn_ExportData.Click += new System.EventHandler(this.btn_ExportData_Click);
            // 
            // btn_ExportRollUp
            // 
            this.btn_ExportRollUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(173)))), ((int)(((byte)(0)))));
            this.btn_ExportRollUp.FlatAppearance.BorderSize = 0;
            this.btn_ExportRollUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ExportRollUp.Location = new System.Drawing.Point(1234, 285);
            this.btn_ExportRollUp.Name = "btn_ExportRollUp";
            this.btn_ExportRollUp.Size = new System.Drawing.Size(75, 23);
            this.btn_ExportRollUp.TabIndex = 28;
            this.btn_ExportRollUp.Text = "Export Roll Up";
            this.btn_ExportRollUp.UseVisualStyleBackColor = false;
            this.btn_ExportRollUp.Click += new System.EventHandler(this.btn_ExportRollUp_Click);
            // 
            // SaveOn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1321, 699);
            this.Controls.Add(this.btn_ExportRollUp);
            this.Controls.Add(this.btn_ExportData);
            this.Controls.Add(this.lbl_RecordsRollUp);
            this.Controls.Add(this.lbl_RecordsData);
            this.Controls.Add(this.btn_RollUp);
            this.Controls.Add(this.btn_RunData);
            this.Controls.Add(this.dgv_RollUp);
            this.Controls.Add(this.dgv_DataTab);
            this.Controls.Add(this.dgv_fileLoad);
            this.Controls.Add(this.btn_UploadFile);
            this.Controls.Add(this.txt_filePath);
            this.Controls.Add(this.btn_SelectFile);
            this.Name = "SaveOn";
            this.Text = "SaveOn";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fileLoad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DataTab)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_RollUp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_SelectFile;
        private System.Windows.Forms.TextBox txt_filePath;
        private System.Windows.Forms.Button btn_UploadFile;
        private System.Windows.Forms.DataGridView dgv_fileLoad;
        private System.Windows.Forms.DataGridView dgv_DataTab;
        private System.Windows.Forms.DataGridView dgv_RollUp;
        private System.Windows.Forms.Button btn_RunData;
        private System.Windows.Forms.Button btn_RollUp;
        private System.Windows.Forms.Label lbl_RecordsData;
        private System.Windows.Forms.Label lbl_RecordsRollUp;
        private System.Windows.Forms.Button btn_ExportData;
        private System.Windows.Forms.Button btn_ExportRollUp;
    }
}