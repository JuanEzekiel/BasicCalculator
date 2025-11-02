using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;



namespace BasicCalculator
{
    public partial class frmBasicCalculator : Form
    {
        public frmBasicCalculator()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Compute_Click(object sender, EventArgs e)
        {
            try
            {
                var num1 = Convert.ToInt32(txtb_num1.Text);
                var num2 = Convert.ToInt32(txtb_num2.Text);
                float result = 0;

                string operation = cbOperator.SelectedItem.ToString();

                switch (operation)
                {
                    case "+":
                        result = BasicComputation.Add(num1, num2);
                        break;
                    case "-":
                        result = BasicComputation.Subtract(num1, num2);
                        break;
                    case "*":
                        result = BasicComputation.Multiply(num1, num2);
                        break;
                    case "/":
                        result = BasicComputation.Divide(num1, num2);
                        break;
                }
                
                rtb_Total.Text = "Total: \n" + result;


            }
            catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void frmBasicCalculator_Load(object sender, EventArgs e)
        {
            string[] operators = { "+", "-", "*", "/" };

            foreach (string op in operators)
            {
                cbOperator.Items.Add(op);
            }
            cbOperator.SelectedIndex = -1;

        }
    }
}
