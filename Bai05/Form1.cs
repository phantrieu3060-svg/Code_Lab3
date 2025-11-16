using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class fMath : Form
    {
        public fMath()
        {
            InitializeComponent();
        }

        private void btn_plus_Click(object sender, EventArgs e)
        {
            if (!Check()) return;
            txb_answer.Text = (Convert.ToDouble(txb_number1.Text) + Convert.ToDouble(txb_number2.Text)).ToString();
        }

        private void btn_sub_Click(object sender, EventArgs e)
        {
            if (!Check()) return;
            txb_answer.Text = (Convert.ToDouble(txb_number1.Text) - Convert.ToDouble(txb_number2.Text)).ToString();
        }

        private void btn_mul_Click(object sender, EventArgs e)
        {
            if (!Check()) return;
            txb_answer.Text = (Convert.ToDouble(txb_number1.Text) * Convert.ToDouble(txb_number2.Text)).ToString();
        }

        private void btn_div_Click(object sender, EventArgs e)
        {
            if (!Check()) return;
            if (txb_number2.Text == "0")
            {
                MessageBox.Show("Không thể thực hiện phép toán chia cho 0","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txb_answer.Text = (Convert.ToDouble(txb_number1.Text) / Convert.ToDouble(txb_number2.Text)).ToString();
        }
        private bool Check()
        {
            if (txb_number1.Text.Length < 1 || txb_number2.Text.Length < 1)
            {
                MessageBox.Show("Hãy nhập đầy đủ các số","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(!Double.TryParse(txb_number1.Text,out double result)||!Double.TryParse(txb_number2.Text,out result))
            {
                MessageBox.Show("Các số nhập vào không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}
