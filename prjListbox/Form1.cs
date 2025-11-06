using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prjListbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double peso = Convert.ToDouble(txtPeso.Text);
                lista.Items.Add(peso);
                txtPeso.Focus();
                txtPeso.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir peso na lista: {ex.Message}");
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (lista.Items.Count > 0)
            {
                lista.Items.Remove(lista.SelectedItem);
            }

        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (lista.Items.Count > 0)
            {
                double peso = Convert.ToDouble(txtPeso.Text);
                lista.Items[lista.SelectedIndex] = peso;
            }
        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            double soma = 0;
            for(int i = 0; i< lista.Items.Count; i++)
            {
                soma += Convert.ToDouble(lista.Items[i]);
            }
            lbResposta.Text = $"A soma é = {soma.ToString()}";
        }

        private void btnMedia_Click(object sender, EventArgs e)
        {
            double soma = 0;
            double media;
            for (int i = 0; i < lista.Items.Count; i++)
            {
                soma += Convert.ToDouble(lista.Items[i]);
            }
            media = soma / lista.Items.Count;
            lbResposta.Text = $"A média é = {media.ToString()}";

        }

        private void btnMaior_Click(object sender, EventArgs e)
        {
            double maior = 0;
            for(int i = 0; i < lista.Items.Count; i++)
            {
                if (Convert.ToDouble(lista.Items[i]) > maior) maior = Convert.ToDouble(lista.Items[i]);
            }
            lbResposta.Text = $"Maior encontrado = {maior.ToString()}";
        }

        private void btnMenor_Click(object sender, EventArgs e)
        {
            double menor = Convert.ToDouble(lista.Items[0]);
            for(int i = 0; i< lista.Items.Count; i++)
            {
                if(Convert.ToDouble(lista.Items[i]) < menor) menor = Convert.ToDouble(lista.Items[i]);
            }
            lbResposta.Text = $"Menor encontrado = {menor.ToString()}";
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            lista.Items.Clear();
            lbResposta.Text = "Resposta:";
        }
    }
}
