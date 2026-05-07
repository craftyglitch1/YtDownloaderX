namespace YtDownloaderX
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtUrl = new TextBox();
            btnMp3 = new Button();
            btnMp4 = new Button();
            btnUpdate = new Button();
            chooseSaveLocation = new FolderBrowserDialog();
            lblOutput = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("DejaVu Sans", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(94, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(120, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "yt downloader";
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(12, 85);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(286, 23);
            txtUrl.TabIndex = 2;
            // 
            // btnMp3
            // 
            btnMp3.Location = new Point(12, 125);
            btnMp3.Name = "btnMp3";
            btnMp3.Size = new Size(143, 47);
            btnMp3.TabIndex = 3;
            btnMp3.Text = "Convert to MP3";
            btnMp3.UseVisualStyleBackColor = true;
            btnMp3.Click += btnMp3_Click;
            // 
            // btnMp4
            // 
            btnMp4.Location = new Point(161, 125);
            btnMp4.Name = "btnMp4";
            btnMp4.Size = new Size(143, 47);
            btnMp4.TabIndex = 4;
            btnMp4.Text = "Convert to MP4";
            btnMp4.UseVisualStyleBackColor = true;
            btnMp4.Click += btnMp4_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(94, 178);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 38);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update Tools";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOutput.Location = new Point(12, 56);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(0, 15);
            lblOutput.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 249);
            Controls.Add(lblOutput);
            Controls.Add(btnUpdate);
            Controls.Add(btnMp4);
            Controls.Add(btnMp3);
            Controls.Add(txtUrl);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "yt downloader";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtUrl;
        private Button btnMp3;
        private Button btnMp4;
        private Button btnUpdate;
        private FolderBrowserDialog chooseSaveLocation;
        private Label lblOutput;
    }
}
