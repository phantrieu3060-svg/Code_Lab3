namespace Bai01
{
    partial class fMainForm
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
            this.btnOpenNewForm = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblThaoTac = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnOpenNewForm
            // 
            this.btnOpenNewForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenNewForm.Location = new System.Drawing.Point(212, 135);
            this.btnOpenNewForm.Name = "btnOpenNewForm";
            this.btnOpenNewForm.Size = new System.Drawing.Size(183, 52);
            this.btnOpenNewForm.TabIndex = 0;
            this.btnOpenNewForm.Text = "Open child form";
            this.btnOpenNewForm.UseVisualStyleBackColor = true;
            this.btnOpenNewForm.Click += new System.EventHandler(this.btnOpenNewForm_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(212, 215);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(183, 52);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Closing";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblThaoTac
            // 
            this.lblThaoTac.AutoSize = true;
            this.lblThaoTac.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThaoTac.Location = new System.Drawing.Point(212, 91);
            this.lblThaoTac.Name = "lblThaoTac";
            this.lblThaoTac.Size = new System.Drawing.Size(89, 20);
            this.lblThaoTac.TabIndex = 2;
            this.lblThaoTac.Text = "Thao tác: ";
            // 
            // fMainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(646, 433);
            this.Controls.Add(this.lblThaoTac);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpenNewForm);
            this.Name = "fMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vòng đời form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOpenNewForm;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblThaoTac;
    }
}

