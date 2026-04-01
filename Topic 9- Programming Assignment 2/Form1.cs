using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9__Programming_Assignment_2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeComponent();
            btnQuit.Enabled = false;
            EnableQuitIfDone();
        }
        
        //Multiplication
        private void btnCalc1_Click(object sender, EventArgs e)
        {
            int a = 8;
            int b = 8;
            lblAns1.Text = $"{a} * {b} = {a * b}";
            btnCalc1.Enabled = false;
            EnableQuitIfDone();
        }

        //Division
        private void btnCalc2_Click(object sender, EventArgs e)
        {
            int a = 20;
            int b = 5;
            lblAns2.Text = $"{a} / {b} = {a / b}";
            btnCalc2.Enabled = false;
            EnableQuitIfDone();
        }

         //Addition
        private void btnCalc3_Click(object sender, EventArgs e)
        {
            int a = 12;
            int b = 7;
            lblAns3.Text = $"{a} + {b} = {a + b}";
            btnCalc3.Enabled = false;
            EnableQuitIfDone();
        }

        //Subtraction
        private void btnCalc4_Click(object sender, EventArgs e)
        {
            int a = 15;
            int b = 4;
            lblAns4.Text = $"{a} - {b} = {a - b}";
            btnCalc4.Enabled = false;
            EnableQuitIfDone(); 
        }

        //Quit
        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();        
        
        }

        
        private void EnableQuitIfDone()
        {
            if (!btnCalc1.Enabled && !btnCalc2.Enabled && !btnCalc3.Enabled && !btnCalc4.Enabled)
            {
          
                
                btnQuit.Enabled = true;
            }
       
        }





    }
}
