using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROFESORPRACTICA18092025
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Pila crack = new Pila();    
        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            crack.Apilar(textBox1.Text);
            crack.mostrar(listBox1);
            textBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            crack.desapilar();
            crack.mostrar(listBox1);
            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            crack.vistaso();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            crack.Contador();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            crack.Clear();
            crack.mostrar(listBox1);
            textBox1.Clear();
        }
    }
}
