namespace Bai05
{
    partial class fMath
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
            this.pnl_Number1 = new System.Windows.Forms.Panel();
            this.txb_number1 = new System.Windows.Forms.TextBox();
            this.lbl_number1 = new System.Windows.Forms.Label();
            this.pnl_number2 = new System.Windows.Forms.Panel();
            this.txb_number2 = new System.Windows.Forms.TextBox();
            this.lbl_number2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_div = new System.Windows.Forms.Button();
            this.btn_mul = new System.Windows.Forms.Button();
            this.btn_sub = new System.Windows.Forms.Button();
            this.btn_plus = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txb_answer = new System.Windows.Forms.TextBox();
            this.lbl_answer = new System.Windows.Forms.Label();
            this.pnl_Number1.SuspendLayout();
            this.pnl_number2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Number1
            // 
            this.pnl_Number1.Controls.Add(this.txb_number1);
            this.pnl_Number1.Controls.Add(this.lbl_number1);
            this.pnl_Number1.Location = new System.Drawing.Point(76, 23);
            this.pnl_Number1.Name = "pnl_Number1";
            this.pnl_Number1.Size = new System.Drawing.Size(286, 47);
            this.pnl_Number1.TabIndex = 0;
            this.pnl_Number1.Tag = "0";
            // 
            // txb_number1
            // 
            this.txb_number1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_number1.Location = new System.Drawing.Point(101, 7);
            this.txb_number1.Name = "txb_number1";
            this.txb_number1.Size = new System.Drawing.Size(173, 26);
            this.txb_number1.TabIndex = 1;
            this.txb_number1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_number1
            // 
            this.lbl_number1.AutoSize = true;
            this.lbl_number1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_number1.Location = new System.Drawing.Point(4, 14);
            this.lbl_number1.Name = "lbl_number1";
            this.lbl_number1.Size = new System.Drawing.Size(78, 17);
            this.lbl_number1.TabIndex = 0;
            this.lbl_number1.Text = "Number 1";
            // 
            // pnl_number2
            // 
            this.pnl_number2.Controls.Add(this.txb_number2);
            this.pnl_number2.Controls.Add(this.lbl_number2);
            this.pnl_number2.Location = new System.Drawing.Point(76, 105);
            this.pnl_number2.Name = "pnl_number2";
            this.pnl_number2.Size = new System.Drawing.Size(286, 47);
            this.pnl_number2.TabIndex = 1;
            this.pnl_number2.Tag = "0";
            // 
            // txb_number2
            // 
            this.txb_number2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_number2.Location = new System.Drawing.Point(101, 7);
            this.txb_number2.Name = "txb_number2";
            this.txb_number2.Size = new System.Drawing.Size(173, 26);
            this.txb_number2.TabIndex = 2;
            this.txb_number2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_number2
            // 
            this.lbl_number2.AutoSize = true;
            this.lbl_number2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_number2.Location = new System.Drawing.Point(4, 14);
            this.lbl_number2.Name = "lbl_number2";
            this.lbl_number2.Size = new System.Drawing.Size(78, 17);
            this.lbl_number2.TabIndex = 0;
            this.lbl_number2.Text = "Number 2";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_div);
            this.panel1.Controls.Add(this.btn_mul);
            this.panel1.Controls.Add(this.btn_sub);
            this.panel1.Controls.Add(this.btn_plus);
            this.panel1.Location = new System.Drawing.Point(63, 179);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(299, 53);
            this.panel1.TabIndex = 2;
            this.panel1.Tag = "2";
            // 
            // btn_div
            // 
            this.btn_div.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_div.Location = new System.Drawing.Point(216, 4);
            this.btn_div.Name = "btn_div";
            this.btn_div.Size = new System.Drawing.Size(58, 46);
            this.btn_div.TabIndex = 6;
            this.btn_div.Text = "/";
            this.btn_div.UseVisualStyleBackColor = true;
            this.btn_div.Click += new System.EventHandler(this.btn_div_Click);
            // 
            // btn_mul
            // 
            this.btn_mul.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_mul.Location = new System.Drawing.Point(152, 4);
            this.btn_mul.Name = "btn_mul";
            this.btn_mul.Size = new System.Drawing.Size(58, 46);
            this.btn_mul.TabIndex = 5;
            this.btn_mul.Text = "*";
            this.btn_mul.UseVisualStyleBackColor = true;
            this.btn_mul.Click += new System.EventHandler(this.btn_mul_Click);
            // 
            // btn_sub
            // 
            this.btn_sub.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sub.Location = new System.Drawing.Point(88, 4);
            this.btn_sub.Name = "btn_sub";
            this.btn_sub.Size = new System.Drawing.Size(58, 46);
            this.btn_sub.TabIndex = 4;
            this.btn_sub.Text = "-";
            this.btn_sub.UseVisualStyleBackColor = true;
            this.btn_sub.Click += new System.EventHandler(this.btn_sub_Click);
            // 
            // btn_plus
            // 
            this.btn_plus.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_plus.Location = new System.Drawing.Point(24, 3);
            this.btn_plus.Name = "btn_plus";
            this.btn_plus.Size = new System.Drawing.Size(58, 46);
            this.btn_plus.TabIndex = 3;
            this.btn_plus.Text = "+";
            this.btn_plus.UseVisualStyleBackColor = true;
            this.btn_plus.Click += new System.EventHandler(this.btn_plus_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txb_answer);
            this.panel2.Controls.Add(this.lbl_answer);
            this.panel2.Location = new System.Drawing.Point(76, 256);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(286, 47);
            this.panel2.TabIndex = 3;
            this.panel2.Tag = "3";
            // 
            // txb_answer
            // 
            this.txb_answer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_answer.Location = new System.Drawing.Point(101, 7);
            this.txb_answer.Name = "txb_answer";
            this.txb_answer.ReadOnly = true;
            this.txb_answer.Size = new System.Drawing.Size(173, 26);
            this.txb_answer.TabIndex = 7;
            this.txb_answer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_answer
            // 
            this.lbl_answer.AutoSize = true;
            this.lbl_answer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_answer.Location = new System.Drawing.Point(4, 14);
            this.lbl_answer.Name = "lbl_answer";
            this.lbl_answer.Size = new System.Drawing.Size(60, 17);
            this.lbl_answer.TabIndex = 0;
            this.lbl_answer.Text = "Answer";
            // 
            // fMath
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(447, 325);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnl_number2);
            this.Controls.Add(this.pnl_Number1);
            this.Name = "fMath";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Math";
            this.pnl_Number1.ResumeLayout(false);
            this.pnl_Number1.PerformLayout();
            this.pnl_number2.ResumeLayout(false);
            this.pnl_number2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Number1;
        private System.Windows.Forms.TextBox txb_number1;
        private System.Windows.Forms.Label lbl_number1;
        private System.Windows.Forms.Panel pnl_number2;
        private System.Windows.Forms.TextBox txb_number2;
        private System.Windows.Forms.Label lbl_number2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_div;
        private System.Windows.Forms.Button btn_mul;
        private System.Windows.Forms.Button btn_sub;
        private System.Windows.Forms.Button btn_plus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txb_answer;
        private System.Windows.Forms.Label lbl_answer;
    }
}

