using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DescuentosCsharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {


            decimal ValorVentas;
            decimal DescuentoPorcentaje;
            decimal DescuentoVentas;
            decimal VentasTotales;

            if (!decimal.TryParse(txtValorVenta.Text, out ValorVentas))
            {
                MessageBox.Show("The textBox is Empty!");
            }
            else
            {
                if (ValorVentas >= 500)
                {
                    DescuentoPorcentaje = 0.30m;

                    /*En C#, la m (o M) al final de un número es un sufijo literal que
                     le indica explícitamente al compilador que ese número debe tratarse 
                    como un tipo de dato decimal*/
                }
                else if (ValorVentas >= 300 && ValorVentas <= 499)
                {
                    DescuentoPorcentaje = 0.20m;
                }
                else if (ValorVentas >= 100 && ValorVentas <= 299)
                {
                    DescuentoPorcentaje = 0.10m;

                }
                else DescuentoPorcentaje = 0;


                DescuentoVentas = ValorVentas * DescuentoPorcentaje;
                VentasTotales = ValorVentas - DescuentoVentas;

                txtVentaFinal.Text = VentasTotales.ToString();
                txtDescuentoPorcentaje.Text = DescuentoPorcentaje.ToString();
                txtDescuento.Text = DescuentoVentas.ToString();

            }


        }

        private void Limpar_Click(object sender, EventArgs e)
        {
            txtValorVenta.Text = "";
            txtDescuento.Text = "";
            txtDescuentoPorcentaje.Text = "";
            txtVentaFinal.Text = "";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("A continuación se cerrára la aplicación", "Cerrar Aplicación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();

        }
    }

}
