using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5, result;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            //AbsoluteValue 

            double absoluteValue1  = Math.Abs(num1);
            double absoluteValue2 = Math.Abs(num2);
            double absoluteValue3 = Math.Abs(num3);
            double absoluteValue4 = Math.Abs(num4);
            double absoluteValue5 = Math.Abs(num5);
            


            //squareRoot
            double squareRoot1 = Math.Round(Math.Sqrt(num1), 2);
            double squareRoot2 = Math.Round(Math.Sqrt(num2), 2);
            double squareRoot3 = Math.Round(Math.Sqrt(num3), 2);
            double squareRoot4 = Math.Round(Math.Sqrt(num4), 2);
            double squareRoot5 = Math.Round(Math.Sqrt(num5), 2);
             
            //FloorValue
            double floorValue1 = Math.Floor(num1);
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1,
            num2), num3), num4), num5);

            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1,
            num2), num3), num4), num5);

            label7.Text =
                "Absolute Value " + absoluteValue1 + " " + absoluteValue2 + " " + absoluteValue3 + " " + absoluteValue4 + " " + absoluteValue5 +
                "\nSquareRoot " + squareRoot1 + " " + squareRoot2 + " " + squareRoot3 + " " + squareRoot4 + " " + squareRoot5 +
                "\nfloorValue " + floorValue1 + " " + floorValue2 + " " + floorValue3 + " " + floorValue4 + " " + floorValue5 +
                "\nMaximum Value: " + max +
                "\nMinimum Value: " + min;
                


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

        }
    }
}
