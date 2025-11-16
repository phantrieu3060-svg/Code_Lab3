using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai04
{
    public partial class fChangeBackColor : Form
    {
        public fChangeBackColor()
        {
            InitializeComponent();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cldl_BackColor.ShowDialog();
            this.BackColor = cldl_BackColor.Color;
        }
    }
}
