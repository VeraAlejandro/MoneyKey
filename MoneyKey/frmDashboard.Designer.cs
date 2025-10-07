namespace MoneyKey
{
    partial class frmDashboard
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
            this.btnCloseD = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCloseD
            // 
            this.btnCloseD.Location = new System.Drawing.Point(853, 12);
            this.btnCloseD.Name = "btnCloseD";
            this.btnCloseD.Size = new System.Drawing.Size(40, 34);
            this.btnCloseD.TabIndex = 3;
            this.btnCloseD.Text = "X";
            this.btnCloseD.UseVisualStyleBackColor = true;
            this.btnCloseD.Click += new System.EventHandler(this.btnCloseD_Click);
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 685);
            this.Controls.Add(this.btnCloseD);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDashboard";
            this.Text = "frmDashboard";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCloseD;
    }
}