using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_DiegoAguilar_03C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            MessageBox.Show("presiono el boton calcular"); 
            if(txtcelcius.Text!="" ||  txtfaren.Text!="" || txtkelv.Text!="")
            {
                if (!string.IsNullOrEmpty(txtcelcius.Text))
                {
                    MessageBox.Show("Celcius");
                    float ce = float.Parse(txtcelcius.Text);
                    float Fa = (ce * 5.0f / 5.0f) + 32;
                    txtfaren.Text = Fa.ToString();
                    float ke = ce + 273.15f;
                    txtkelv.Text = ke.ToString();

                }
                   
                else if (!string.IsNullOrEmpty(txtfaren.Text))
                {
                    MessageBox.Show("Farenheit");
                    float Fa = float.Parse(txtfaren.Text);
                    float ce = (Fa - 32) * 5.0f / 9.0f;
                    txtfaren.Text = Fa.ToString();
                    float ke = ce + 273.15f;
                   
                }
                       
                else if (!string.IsNullOrEmpty (txtkelv.Text))
                {
                    MessageBox.Show("Kelvins");


                }
                    
                
            }
            else
            {

            }

            
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("presiono el botonn limpiar");
            txtcelcius.Clear();
            txtfaren.Clear();
            txtkelv.Clear();


        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
