using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cinema_bufe_satis_sitesi3._20
{
    public partial class  Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int till = 0;
        private void fnsh_Click(object sender, EventArgs e)
        {
            int corn, water, drinks, ticket, total;
            corn = Convert.ToInt16(crn.Text);
            water = Convert.ToInt16(wtr.Text);
            drinks = Convert.ToInt16(drks.Text);
            ticket = Convert.ToInt16(tckt.Text);

            total = corn * 4 + water * 1 + drinks * 5 + ticket * 10;
            Lbltotal.Text = Convert.ToString(total + "$");

            till = till + total;
            LblTill.Text = Convert.ToString(till + "$");

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            crn.Clear();
            wtr.Clear(); 
            drks.Clear();
            tckt.Clear();
            crn.Focus();

        }
    }
}
