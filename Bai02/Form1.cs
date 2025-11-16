using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += RePaint;
            this.Invalidate();
        }

      private void RePaint (object sender, PaintEventArgs e)
        {
            var rnd = new Random();
            Graphics g = e.Graphics;
            int x= rnd.Next(0, this.ClientSize.Width);
            int y= rnd.Next(0, this.ClientSize.Height);
            g.DrawString("Paint Event", new Font("Arial", 20), Brushes.Red, x, y);
        }
        private void btnRePaint_Click(object sender, EventArgs e)
        {
            this.Invalidate();
        }
    }
}
