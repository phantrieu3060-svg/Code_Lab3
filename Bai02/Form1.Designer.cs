namespace Bai02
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
            this.btnRePaint = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRePaint
            // 
            this.btnRePaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRePaint.Location = new System.Drawing.Point(9, 10);
            this.btnRePaint.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRePaint.Name = "btnRePaint";
            this.btnRePaint.Size = new System.Drawing.Size(94, 26);
            this.btnRePaint.TabIndex = 0;
            this.btnRePaint.Text = "Vẽ lại";
            this.btnRePaint.UseVisualStyleBackColor = true;
            this.btnRePaint.Click += new System.EventHandler(this.btnRePaint_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 449);
            this.Controls.Add(this.btnRePaint);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Paint Event";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRePaint;
    }
}

