using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace unitconverter
{
    public partial class Form1 : Form
    {
        int choice = 0;
        double value = 0;
        double outputnum = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            choice = Convert.ToInt32(choiceInput.Text);
            value = Convert.ToDouble(valueInput.Text);

            if (choice == 1)
            {
                ItoC();
            }
            else if (choice == 2)
            {
                FtoC();
            }
            else if (choice == 3)
            {
                YtoM();
            }
            else if (choice == 4)
            {
                MtoK();
            }
        }

        private void ItoC()
        {
            outputnum = value * 2.54;
            outputLable.Text = value + " Inches is " + outputnum + " Centimeters";

        }

        private void FtoC()
        {
            outputnum = value * 30.48;
            outputLable.Text = value + " Feet is " + outputnum + " Centimeters";

        }

        private void YtoM()
        {
            outputnum = value * 0.91;
            outputLable.Text = value + " Yards is " + outputnum + " Meters";

        }


        private void MtoK()
        {
            outputnum = value * 1.6;
            outputLable.Text = value + " Miles is " + outputnum + " Kilometers";

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }



}
