using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyCalculator_Exampel
{
    public partial class Form1 : Form
    {
        ICalculate calculate;
        public Form1()
        {
            InitializeComponent();
            calculate = new Calculate();
        }

        private void Form1_Load(object sender, EventArgs e)

        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void M_Click(object sender, EventArgs e)
        {
            int Minus = calculate.Minus(int.Parse(TXTNumber.Value.ToString()), int.Parse(TXTNumber2.Value.ToString()));
            MessageBox.Show("minus is:" + Minus);
        }

        private void Plus_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {

                int sum = calculate.Plus((int)TXTNumber.Value, (int)TXTNumber2.Value);
                MessageBox.Show("Sum is:" + sum);
            }

        }

        bool ValidateInputs()
        {
            bool isvalid = true;

            if (TXTNumber.Value == 0)
            {
                isvalid = false;
                MessageBox.Show("لطفا عدد اول را وارد کنید");


            }
            else
            {
                if (TXTNumber2.Value == 0)
                {
                    isvalid = false;
                    MessageBox.Show("لطفا عدد 2 را وارد کنید");

                }
            }
            return isvalid;
        }

        private void btnMultipel_Click(object sender, EventArgs e)
        {
            if (ValidateInputs()) {
                int multiple = calculate.MultiPle((int)TXTNumber.Value, (int)TXTNumber2.Value);
                MessageBox.Show("multiple is:" + multiple);
            }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (ValidateInputs()) {
                int divide = calculate.Divide((int)TXTNumber.Value, (int)TXTNumber2.Value);
                MessageBox.Show("multiple is:" + divide);
            }
        }
    }
}
