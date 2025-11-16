using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai07
{
    public partial class Form1 : Form
    {
        public class Ghe
        {
            public int TrangThai {  get; set; }
            public int Gia { get; set; }
            public Ghe(int trangThai, int gia)
            {
                TrangThai = trangThai;
                Gia = gia;
            }
        }

        public Ghe[] ds = new Ghe[15];
            
        public List<Button> Buttons = new List<Button>();
        public Form1()
        {
            InitializeComponent();
            Buttons.Add(btn1);
            Buttons.Add(btn2);
            Buttons.Add(btn3);
            Buttons.Add(btn4);
            Buttons.Add(btn5);
            Buttons.Add(btn6);
            Buttons.Add(btn7);
            Buttons.Add(btn8);
            Buttons.Add(btn9);
            Buttons.Add(btn10);
            Buttons.Add(btn11);
            Buttons.Add(btn12);
            Buttons.Add(btn13);
            Buttons.Add(btn14);
            Buttons.Add(btn15);
            for (int i = 0; i < 5; i++)
            {
                ds[i] = new Ghe(0, 5000);
            }
            for (int i = 5; i < 10; i++)
            {
                ds[i] = new Ghe(0, 6500);
            }
            for (int i = 10; i < 15; i++)
            {
                ds[i] = new Ghe(0, 8000);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (ds[0].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[0].TrangThai = Math.Abs(ds[0].TrangThai-1);
            if (ds[0].TrangThai == 1)
            {
                btn1.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[0].Gia).ToString();
            }
            else
            {
                btn1.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[0].Gia).ToString();
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (ds[1].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[1].TrangThai = Math.Abs(ds[1].TrangThai - 1);
            if (ds[1].TrangThai == 1)
            {
                btn2.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[1].Gia).ToString();
            }
            else
            {
                btn2.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[1].Gia).ToString();
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (ds[2].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[2].TrangThai = Math.Abs(ds[2].TrangThai - 1);
            if (ds[2].TrangThai == 1)
            {
                btn3.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[2].Gia).ToString();
            }
            else
            {
                btn3.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[2].Gia).ToString();
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (ds[3].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[3].TrangThai = Math.Abs(ds[3].TrangThai - 1);
            if (ds[3].TrangThai == 1)
            {
                btn4.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[3].Gia).ToString();
            }
            else
            {
                btn4.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[3].Gia).ToString();
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (ds[4].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[4].TrangThai = Math.Abs(ds[4].TrangThai - 1);
            if (ds[4].TrangThai == 1)
            {
                btn5.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[4].Gia).ToString();
            }
            else
            {
                btn5.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[4].Gia).ToString();
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (ds[5].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[5].TrangThai = Math.Abs(ds[5].TrangThai - 1);
            if (ds[5].TrangThai == 1)
            {
                btn6.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[5].Gia).ToString();
            }
            else
            {
                btn6.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[5].Gia).ToString();
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (ds[6].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[6].TrangThai = Math.Abs(ds[6].TrangThai - 1);
            if (ds[6].TrangThai == 1) btn7.BackColor = Color.Green;
            else btn7.BackColor = Color.White;
            if (ds[6].TrangThai == 1)
            {
                btn7.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[6].Gia).ToString();
            }
            else
            {
                btn7.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[6].Gia).ToString();
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (ds[7].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[7].TrangThai = Math.Abs(ds[7].TrangThai - 1);
            if (ds[7].TrangThai == 1) btn8.BackColor = Color.Green;
            if (ds[7].TrangThai == 1)
            {
                btn8.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[7].Gia).ToString();
            }
            else
            {
                btn8.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[7].Gia).ToString();
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (ds[8].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[8].TrangThai = Math.Abs(ds[8].TrangThai - 1);
            if (ds[8].TrangThai == 1)
            {
                btn9.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[8].Gia).ToString();
            }
            else
            {
                btn9.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[8].Gia).ToString();
            }
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            if (ds[9].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[9].TrangThai = Math.Abs(ds[9].TrangThai - 1);
            if (ds[9].TrangThai == 1)
            {
                btn10.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[9].Gia).ToString();
            }
            else
            {
                btn10.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[9].Gia).ToString();
            }
        }

        private void btn11_Click(object sender, EventArgs e)
        {
            if (ds[10].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[10].TrangThai = Math.Abs(ds[10].TrangThai - 1);
            if (ds[10].TrangThai == 1)
            {
                btn11.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[10].Gia).ToString();
            }
            else
            {
                btn11.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[10].Gia).ToString();
            }
        }

        private void btn12_Click(object sender, EventArgs e)
        {
            if (ds[11].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[11].TrangThai = Math.Abs(ds[11].TrangThai - 1);
            if (ds[11].TrangThai == 1)
            {
                btn12.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[11].Gia).ToString();
            }
            else
            {
                btn12.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[11].Gia).ToString();
            }
        }

        private void btn13_Click(object sender, EventArgs e)
        {
            if (ds[12].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[12].TrangThai = Math.Abs(ds[12].TrangThai - 1);
            if (ds[12].TrangThai == 1)
            {
                btn13.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[12].Gia).ToString();
            }
            else
            {
                btn13.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[12].Gia).ToString();
            }
        }

        private void btn14_Click(object sender, EventArgs e)
        {
            if (ds[13].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[13].TrangThai = Math.Abs(ds[13].TrangThai - 1);
            if (ds[13].TrangThai == 1)
            {
                btn14.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[13].Gia).ToString();
            }
            else
            {
                btn14.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[13].Gia).ToString();
            }
        }

        private void btn15_Click(object sender, EventArgs e)
        {
            if (ds[14].TrangThai == -1)
            {
                MessageBox.Show("Vị trí đã được chọn", "Thông báo");
                return;
            }
            ds[14].TrangThai = Math.Abs(ds[14].TrangThai - 1);
            if (ds[14].TrangThai == 1)
            {
                btn15.BackColor = Color.Green;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) + ds[14].Gia).ToString();
            }
            else
            {
                btn15.BackColor = Color.White;
                txbTotal.Text = (Convert.ToInt32(txbTotal.Text) - ds[14].Gia).ToString();
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ds.Length; i++) {
                if (ds[i].TrangThai == 1)
                {
                    ds[i].TrangThai = -1;
                    Buttons[i].BackColor = Color.Yellow;
                }
            }
            txbTotal.Text = "0";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ds.Length; i++)
            {
                if (ds[i].TrangThai == 1)
                {
                    ds[i].TrangThai = 0;
                    Buttons[i].BackColor = Color.White;
                }
            }
            txbTotal.Text = "0";
        }
    }
}
