using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{
    public partial class fCalculator : Form
    {
        public double? number1=null, number2=null;
        public string operation = "";
        public fCalculator()
        {
            InitializeComponent();
        }

        private void btn_0_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "0";
        }
       
        private void btn_1_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "1";
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "2";
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "3";
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "4";
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "5";
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
             txb_answer.Text+= "6";
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "7";
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "8";
        }

        private void btn_dot_Click(object sender, EventArgs e)
        {
            if (txb_answer.Text.IndexOf('.') == -1)
                txb_answer.Text += ".";
        }

        private void btn_plus_Click(object sender, EventArgs e)
        {
            number1 = Convert.ToDouble(txb_answer.Text);
            operation = "+";
            txb_answer.Text = "";
        }

        private void btn_equal_Click(object sender, EventArgs e)
        {
            if (txb_answer.Text!="")number2 = Convert.ToDouble(txb_answer.Text);
            else number2 = 0;
            switch (operation)
                {
                    case "+":
                        txb_answer.Text = Convert.ToString(number1 + number2);
                        break;
                    case "-":
                        txb_answer.Text = Convert.ToString(number1 - number2);
                        break;
                    case "*":
                        txb_answer.Text = Convert.ToString(number1 * number2);
                        break;
                    case "/":
                        if (number2 == 0)
                        {
                            MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txb_answer.Text = "";
                        }
                        txb_answer.Text = Convert.ToString(number1 / number2);
                        break;
                    case "%":
                        if (number2 == 0)
                         { 
                            MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txb_answer.Text = "";
                         }
                    txb_answer.Text = Convert.ToString(number1 % number2);
                        break;
                }
        }

        private void bnt_ce_Click(object sender, EventArgs e)
        {
            txb_answer.Text = "";
        }

        private void btn_c_Click(object sender, EventArgs e)
        {
            txb_answer.Text = "";
            number1 = null;
            number2 = null;
            operation = "";
        }

        private void btn_sub_Click(object sender, EventArgs e)
        {
            number1 = Convert.ToDouble(txb_answer.Text);
            txb_answer.Text = "";
            operation = "-";
        }

        private void btn_mul_Click(object sender, EventArgs e)
        {
            number1 = Convert.ToDouble(txb_answer.Text);
            txb_answer.Text= "";
            operation = "*";
        }

        private void btn_div_Click(object sender, EventArgs e)
        {
            number1 = Convert.ToDouble(txb_answer.Text);
            txb_answer.Text = "";
            operation = "/";
        }

        private void btn_opposite_Click(object sender, EventArgs e)
        {
            txb_answer.Text = Convert.ToString(-Convert.ToDouble(txb_answer.Text));
        }

        private void btn_reverse_Click(object sender, EventArgs e)
        {
            txb_answer.Text = Convert.ToString(1/Convert.ToDouble(txb_answer.Text));
        }

        private void btn_mod_Click(object sender, EventArgs e)
        {
            number1 = Convert.ToDouble(txb_answer.Text);
            txb_answer.Text = "";
            operation = "%";
        }

        private void btn_sqrt_Click(object sender, EventArgs e)
        {
            txb_answer.Text = Convert.ToString(Math.Sqrt(Convert.ToDouble(txb_answer.Text)));
        }

        private void btn_backspace_Click(object sender, EventArgs e)
        {
            txb_answer.Text = txb_answer.Text.Remove(txb_answer.Text.Length - 1, 1);
        }

   
        private void btn_9_Click(object sender, EventArgs e)
        {
            txb_answer.Text += "9";
        }
    }
}
