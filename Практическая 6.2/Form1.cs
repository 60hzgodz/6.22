using RKIS_PRR_6._2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Практическая_6._2
{
    public partial class Form1 : Form
    {
        private MultiplexFacade facade = new MultiplexFacade();
    
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Random rnd = new Random();
            //switch (rnd.Next(0,4))
            //{
            //    case 0:
            //        richTextBoxCinema.Text = facade.GetCinemaInfo();
            //        break;
            //        case 1:
            //        richTextBoxCafe.Text = facade.GetCafeInfo();
            //        break;
            //        case 2:
            //        richTextBoxBowling.Text = facade.GetBowlingInfo();
            //        break;
            //    case 4:
            //        richTextBoxBowling.Text = facade.GetBowlingInfo();
            //        break;
            //}


            richTextBoxCinema.Text = facade.GetCinemaInfo();
            richTextBoxCafe.Text = facade.GetCafeInfo();
            richTextBoxBowling.Text = facade.GetBowlingInfo();
            richTextBoxKids.Text = facade.GetKidsAreaInfo();
        }
    }
}
        
    

