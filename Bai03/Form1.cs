using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai03
{
    public partial class fChangeBackground : Form
    {
        public fChangeBackground()
        {
            InitializeComponent();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            var rnd = new Random();
            this.BackColor= Color.FromArgb(rnd.Next(0,256), rnd.Next(0,256),rnd.Next(0,256));
        }
    }
}
