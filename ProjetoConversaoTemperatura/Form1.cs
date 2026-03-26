using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoConversaoTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtValor.Text != string.Empty)
            {
                double valor = Convert.ToDouble(txtValor.Text);
                int opcao = 0;

                valor = Convert.ToDouble(txtValor.Text);

                // Identifica qual RadioButton está marcado
                if (radCelsiusFahrenheit.Checked)
                {
                    opcao = 1;
                }
                else if (radFahrenheitCelsius.Checked)
                {
                    opcao = 2;
                }
                else if (radCelsiusKelvin.Checked)
                {
                    opcao = 3;
                }
                else if (radKelvinCelsius.Checked)
                {
                    opcao = 4;
                }

                // Switch case para conversão
                switch (opcao)
                {
                    case 1:
                        lblResultado.Text = ((valor * 9 / 5) + 32).ToString("F2");
                        break;

                    case 2:
                        lblResultado.Text = ((valor - 32) * 5 / 9).ToString("F2");
                        break;

                    case 3:
                        lblResultado.Text = (valor + 273.15).ToString("F2");
                        break;

                    case 4:
                        lblResultado.Text = (valor - 273.15).ToString("F2");
                        break;

                    default:
                        MessageBox.Show("Selecione uma opção!", "Atenção!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        return;
                }
            }
            else
            {
                MessageBox.Show("Informe um valor para conversão", "Atenção!!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtValor.Clear();
            lblResultado.Text = "";
            radCelsiusFahrenheit.Checked = false;
            radFahrenheitCelsius.Checked = false;
            radCelsiusKelvin.Checked = false;
            radKelvinCelsius.Checked = false;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Finalizar Sistema?", "Informação", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
