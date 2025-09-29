namespace Queryable
{
    partial class FlexAccess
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
            this.dgv_Results = new System.Windows.Forms.DataGridView();
            this.btn_ALL = new System.Windows.Forms.Button();
            this.btn_Full = new System.Windows.Forms.Button();
            this.btn_NoOncHIV = new System.Windows.Forms.Button();
            this.btn_NoHIV = new System.Windows.Forms.Button();
            this.btn_NoOnc = new System.Windows.Forms.Button();
            this.txt_Year = new System.Windows.Forms.TextBox();
            this.lbl_Year = new System.Windows.Forms.Label();
            this.lbl_Month = new System.Windows.Forms.Label();
            this.txt_Month = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Results)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Results
            // 
            this.dgv_Results.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Results.Location = new System.Drawing.Point(1082, 502);
            this.dgv_Results.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_Results.Name = "dgv_Results";
            this.dgv_Results.RowTemplate.Height = 24;
            this.dgv_Results.Size = new System.Drawing.Size(180, 122);
            this.dgv_Results.TabIndex = 0;
            this.dgv_Results.Visible = false;
            // 
            // btn_ALL
            // 
            this.btn_ALL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_ALL.FlatAppearance.BorderSize = 0;
            this.btn_ALL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ALL.Location = new System.Drawing.Point(27, 252);
            this.btn_ALL.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ALL.Name = "btn_ALL";
            this.btn_ALL.Size = new System.Drawing.Size(88, 47);
            this.btn_ALL.TabIndex = 1;
            this.btn_ALL.Text = "ALL";
            this.btn_ALL.UseVisualStyleBackColor = false;
            this.btn_ALL.Click += new System.EventHandler(this.btn_ALL_Click);
            // 
            // btn_Full
            // 
            this.btn_Full.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_Full.FlatAppearance.BorderSize = 0;
            this.btn_Full.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Full.Location = new System.Drawing.Point(27, 322);
            this.btn_Full.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Full.Name = "btn_Full";
            this.btn_Full.Size = new System.Drawing.Size(88, 47);
            this.btn_Full.TabIndex = 2;
            this.btn_Full.Text = "FULL";
            this.btn_Full.UseVisualStyleBackColor = false;
            this.btn_Full.Click += new System.EventHandler(this.btn_Full_Click);
            // 
            // btn_NoOncHIV
            // 
            this.btn_NoOncHIV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_NoOncHIV.FlatAppearance.BorderSize = 0;
            this.btn_NoOncHIV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_NoOncHIV.Location = new System.Drawing.Point(27, 537);
            this.btn_NoOncHIV.Margin = new System.Windows.Forms.Padding(2);
            this.btn_NoOncHIV.Name = "btn_NoOncHIV";
            this.btn_NoOncHIV.Size = new System.Drawing.Size(88, 47);
            this.btn_NoOncHIV.TabIndex = 3;
            this.btn_NoOncHIV.Text = "Exclude Oncology and HIV";
            this.btn_NoOncHIV.UseVisualStyleBackColor = false;
            this.btn_NoOncHIV.Click += new System.EventHandler(this.btn_NoOncHIV_Click);
            // 
            // btn_NoHIV
            // 
            this.btn_NoHIV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_NoHIV.FlatAppearance.BorderSize = 0;
            this.btn_NoHIV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_NoHIV.Location = new System.Drawing.Point(27, 465);
            this.btn_NoHIV.Margin = new System.Windows.Forms.Padding(2);
            this.btn_NoHIV.Name = "btn_NoHIV";
            this.btn_NoHIV.Size = new System.Drawing.Size(88, 47);
            this.btn_NoHIV.TabIndex = 4;
            this.btn_NoHIV.Text = "Exclude HIV";
            this.btn_NoHIV.UseVisualStyleBackColor = false;
            this.btn_NoHIV.Click += new System.EventHandler(this.btn_NoHIV_Click);
            // 
            // btn_NoOnc
            // 
            this.btn_NoOnc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(182)))), ((int)(((byte)(218)))));
            this.btn_NoOnc.FlatAppearance.BorderSize = 0;
            this.btn_NoOnc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_NoOnc.Location = new System.Drawing.Point(27, 396);
            this.btn_NoOnc.Margin = new System.Windows.Forms.Padding(2);
            this.btn_NoOnc.Name = "btn_NoOnc";
            this.btn_NoOnc.Size = new System.Drawing.Size(88, 47);
            this.btn_NoOnc.TabIndex = 5;
            this.btn_NoOnc.Text = "Exclude Oncology";
            this.btn_NoOnc.UseVisualStyleBackColor = false;
            this.btn_NoOnc.Click += new System.EventHandler(this.btn_NoOnc_Click);
            // 
            // txt_Year
            // 
            this.txt_Year.Location = new System.Drawing.Point(68, 180);
            this.txt_Year.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Year.Name = "txt_Year";
            this.txt_Year.Size = new System.Drawing.Size(76, 20);
            this.txt_Year.TabIndex = 6;
            // 
            // lbl_Year
            // 
            this.lbl_Year.AutoSize = true;
            this.lbl_Year.Location = new System.Drawing.Point(24, 185);
            this.lbl_Year.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Year.Name = "lbl_Year";
            this.lbl_Year.Size = new System.Drawing.Size(29, 13);
            this.lbl_Year.TabIndex = 7;
            this.lbl_Year.Text = "Year";
            // 
            // lbl_Month
            // 
            this.lbl_Month.AutoSize = true;
            this.lbl_Month.Location = new System.Drawing.Point(186, 185);
            this.lbl_Month.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Month.Name = "lbl_Month";
            this.lbl_Month.Size = new System.Drawing.Size(37, 13);
            this.lbl_Month.TabIndex = 9;
            this.lbl_Month.Text = "Month";
            // 
            // txt_Month
            // 
            this.txt_Month.Location = new System.Drawing.Point(231, 180);
            this.txt_Month.Margin = new System.Windows.Forms.Padding(2);
            this.txt_Month.Name = "txt_Month";
            this.txt_Month.Size = new System.Drawing.Size(76, 20);
            this.txt_Month.TabIndex = 8;
            // 
            // FlexAccess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1273, 635);
            this.Controls.Add(this.lbl_Month);
            this.Controls.Add(this.txt_Month);
            this.Controls.Add(this.lbl_Year);
            this.Controls.Add(this.txt_Year);
            this.Controls.Add(this.btn_NoOnc);
            this.Controls.Add(this.btn_NoHIV);
            this.Controls.Add(this.btn_NoOncHIV);
            this.Controls.Add(this.btn_Full);
            this.Controls.Add(this.btn_ALL);
            this.Controls.Add(this.dgv_Results);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FlexAccess";
            this.Text = "Flex Access";
            this.Load += new System.EventHandler(this.Form_FlexAccess_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Results)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Results;
        private System.Windows.Forms.Button btn_ALL;
        private System.Windows.Forms.Button btn_Full;
        private System.Windows.Forms.Button btn_NoOncHIV;
        private System.Windows.Forms.Button btn_NoHIV;
        private System.Windows.Forms.Button btn_NoOnc;
        private System.Windows.Forms.TextBox txt_Year;
        private System.Windows.Forms.Label lbl_Year;
        private System.Windows.Forms.Label lbl_Month;
        private System.Windows.Forms.TextBox txt_Month;
    }
}