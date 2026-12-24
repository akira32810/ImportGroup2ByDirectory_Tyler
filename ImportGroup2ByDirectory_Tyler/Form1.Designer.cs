namespace ImportGroup2ByDirectory_Tyler
{
    partial class Form1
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
            this.folderBrowseGroup2Data = new System.Windows.Forms.FolderBrowserDialog();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnExportData = new System.Windows.Forms.Button();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.lblCounterFilesComplete = new System.Windows.Forms.Label();
            this.lblPercentDone = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(10, 23);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(301, 20);
            this.txtPath.TabIndex = 0;
            // 
            // btnExportData
            // 
            this.btnExportData.Location = new System.Drawing.Point(10, 84);
            this.btnExportData.Name = "btnExportData";
            this.btnExportData.Size = new System.Drawing.Size(391, 23);
            this.btnExportData.TabIndex = 1;
            this.btnExportData.Text = "Export Data";
            this.btnExportData.UseVisualStyleBackColor = true;
            this.btnExportData.Click += new System.EventHandler(this.btnExportData_Click);
            // 
            // btnBrowseFolder
            // 
            this.btnBrowseFolder.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnBrowseFolder.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnBrowseFolder.Location = new System.Drawing.Point(326, 22);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseFolder.TabIndex = 2;
            this.btnBrowseFolder.Text = "Browse";
            this.btnBrowseFolder.UseVisualStyleBackColor = false;
            this.btnBrowseFolder.Click += new System.EventHandler(this.btnBrowseFolder_Click);
            // 
            // lblCounterFilesComplete
            // 
            this.lblCounterFilesComplete.AutoSize = true;
            this.lblCounterFilesComplete.Location = new System.Drawing.Point(30, 62);
            this.lblCounterFilesComplete.Name = "lblCounterFilesComplete";
            this.lblCounterFilesComplete.Size = new System.Drawing.Size(0, 13);
            this.lblCounterFilesComplete.TabIndex = 3;
            // 
            // lblPercentDone
            // 
            this.lblPercentDone.AutoSize = true;
            this.lblPercentDone.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblPercentDone.Location = new System.Drawing.Point(323, 62);
            this.lblPercentDone.Name = "lblPercentDone";
            this.lblPercentDone.Size = new System.Drawing.Size(0, 13);
            this.lblPercentDone.TabIndex = 4;
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.CadetBlue;
            this.lblTimer.Location = new System.Drawing.Point(157, 133);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(0, 16);
            this.lblTimer.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 158);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblPercentDone);
            this.Controls.Add(this.lblCounterFilesComplete);
            this.Controls.Add(this.btnBrowseFolder);
            this.Controls.Add(this.btnExportData);
            this.Controls.Add(this.txtPath);
            this.Name = "Form1";
            this.Text = "Export Group 2 Data from Tyler";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FolderBrowserDialog folderBrowseGroup2Data;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnExportData;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Label lblCounterFilesComplete;
        private System.Windows.Forms.Label lblPercentDone;
        private System.Windows.Forms.Label lblTimer;
    }
}

