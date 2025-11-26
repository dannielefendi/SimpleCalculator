using System;
using System.Windows.Forms;

namespace CreateCalculator
{
    public partial class Form1 : Form
    {
        string currentInput = "";
        double result = 0;
        string operation = "";
        bool operationPending = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                Evaluate();
            }

            Button button = (Button)sender;
            operation = button.Text;

            if (string.IsNullOrEmpty(currentInput))
            {
                operationPending = true;
                return;
            }


            if (!double.TryParse(currentInput, out result))
            {
                textBox1.Text = "Invalid";
                return;
            }

            currentInput = "";
            operationPending = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Evaluate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                Evaluate();
            }

            Button button = (Button)sender;
            operation = button.Text;

            if (string.IsNullOrEmpty(currentInput))
            {
                operationPending = true;
                return;
            }


            if (!double.TryParse(currentInput, out result))
            {
                textBox1.Text = "Invalid";
                return;
            }

            currentInput = "";
            operationPending = true;
        }

        private void Evaluate()
        {
            if (!operationPending)
                return;

            if (!double.TryParse(currentInput, out double secondNumber))
            {
                textBox1.Text = "Invalid";
                currentInput = "";
                return;
            }

            switch (operation)
            {
                case "+":
                    result += secondNumber;
                    break;
                case "-":
                    result -= secondNumber;
                    break;
                case "*":
                    result *= secondNumber;
                    break;
                case "/":
                    if (secondNumber != 0)
                        result /= secondNumber;
                    else
                    {
                        textBox1.Text = "Error";
                        return;
                    }
                    break;
            }

            textBox1.Text = result.ToString();
            currentInput = "";
            operationPending = false;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                Evaluate();
            }

            Button button = (Button)sender;
            operation = button.Text;

            if (string.IsNullOrEmpty(currentInput))
            {
                operationPending = true;
                return;
            }


            if (!double.TryParse(currentInput, out result))
            {
                textBox1.Text = "Invalid";
                return;
            }

            currentInput = "";
            operationPending = true;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (operationPending)
            {
                Evaluate();
            }

            Button button = (Button)sender;
            operation = button.Text;

            if (string.IsNullOrEmpty(currentInput))
            {
                operationPending = true;
                return;
            }


            if (!double.TryParse(currentInput, out result))
            {
                textBox1.Text = "Invalid";
                return;
            }

            currentInput = "";
            operationPending = true;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            currentInput = "";
            result = 0;
            operation = "";
            operationPending = false;
            textBox1.Text = "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
