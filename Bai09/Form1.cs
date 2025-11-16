using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbNam.Checked) { ckbNu.Checked = false; }
        }

        private void ckbNu_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbNu.Checked) { ckbNam.Checked = false; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 0)
            {
                var item = listBox1.SelectedItems[0];
                listBox2.Items.Add(item);
                listBox1.Items.Remove(item);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItems.Count > 0)
            {
                var item = listBox2.SelectedItems[0];
                listBox1.Items.Add(item);
                listBox2.Items.Remove(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txbMSSV.Text.Length < 1 || txbHoTen.Text.Length < 1 || cbbChuyenNganh.SelectedItem == null || (ckbNam.Checked == false && ckbNu.Checked == false) || listBox2.Items.Count < 1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string GioiTinh="";
            if (ckbNam.Checked) GioiTinh = "Nam";
            else GioiTinh = "Nữ";
            dataGridView1.Rows.Add(txbMSSV.Text, txbHoTen.Text, cbbChuyenNganh.SelectedItem.ToString(), GioiTinh, listBox2.Items.Count.ToString());
            Reset();
        }
        private void Reset()
        {
            txbHoTen.Text = "";
            txbMSSV.Text = "";
            cbbChuyenNganh.SelectedItem = null;
            ckbNam.Checked = false;
            ckbNu.Checked = false;
            listBox2.Items.Clear();
            listBox1.Items.Clear();
            listBox1.Items.Add("Cơ Sở Dữ Liệu");
            listBox1.Items.Add("Cơ Sở DL NC");
            listBox1.Items.Add("PTTK Hệ Thống thông tin");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
