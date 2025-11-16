using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txbSTK.Text.Length < 1 || txbDiaChi.Text.Length < 1 || txbTen.Text.Length < 1 || txbSoTien.Text.Length < 1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (ListViewItem item1 in lvShow.Items)
            {
                if (item1.SubItems[1].Text == txbSTK.Text)
                {
                    item1.SubItems[2].Text=txbTen.Text;
                    item1.SubItems[3].Text = txbDiaChi.Text;
                    item1.SubItems[4].Text = txbSoTien.Text;
                    MessageBox.Show("Cập nhật dữ liệu thành công!","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txbSTK.Text = txbTen.Text = txbDiaChi.Text = txbSoTien.Text = "";
                    TinhTongTien();
                    return;
                }
            }
            ListViewItem item = new ListViewItem(new string[]
            {
               ( lvShow.Items.Count+1).ToString(),txbSTK.Text,txbTen.Text,txbDiaChi.Text,txbSoTien.Text
            });
            lvShow.Items.Add(item);
            txbSTK.Text = txbTen.Text = txbDiaChi.Text = txbSoTien.Text = "";
            MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TinhTongTien();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (txbSTK.Text.Length < 1)
            {
                MessageBox.Show("Vui lòng nhập số tài khoản cần xóa.","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            
            foreach (ListViewItem item1 in lvShow.Items)
            {
                if (item1.SubItems[1].Text == txbSTK.Text)
                {
                    DialogResult result= MessageBox.Show("Bạn có chắc muốn xóa tài khoản này!","Thông báo",MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        lvShow.Items.Remove(item1);
                        MessageBox.Show("Xóa tài khoản thành công!","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                        for (int i=0; i<lvShow.Items.Count; i++)
                            lvShow.Items[i].SubItems[0].Text= (i+1).ToString();
                        TinhTongTien();
                        txbSTK.Text = txbTen.Text = txbDiaChi.Text = txbSoTien.Text = "";
                    }
                    return;
                }
            }
            MessageBox.Show("Không tình thấy số tài khoản cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void lvShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvShow.SelectedItems.Count > 0)
            {
                ListViewItem item = lvShow.SelectedItems[0];
                txbSTK.Text = item.SubItems[1].Text;
                txbTen.Text = item.SubItems[2].Text;
                txbDiaChi.Text = item.SubItems[3].Text;
                txbSoTien.Text = item.SubItems[4].Text;
            }
        }

        private void TinhTongTien()
        {
            double total = 0;
            if (lvShow.Items.Count > 0)
            {
                foreach (ListViewItem item in lvShow.Items)
                    total += Convert.ToInt32(item.SubItems[4].Text);
                txbTongTien.Text = total.ToString();
            }
            else txbTongTien.Text = "";
        }
    }
}
