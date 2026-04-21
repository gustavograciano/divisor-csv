using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Divisor_CSV
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnSelecionarArquivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Arquivos CSV (*.csv)|*.csv";
                openFileDialog.Title = "Selecionar Arquivo CSV";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtCaminhoArquivo.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnSelecionarDiretorio_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Selecione o diretório de destino para os arquivos divididos.";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    txtDiretorioSaida.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

        private void btnIniciarDivisao_Click(object sender, EventArgs e)
        {
            string arquivoCsv = txtCaminhoArquivo.Text;
            int tamanhoMaximoLinhas = Convert.ToInt32(txtTamanhoMaximoLinhas.Text);
            string diretorioSaida = txtDiretorioSaida.Text;

            if (string.IsNullOrEmpty(arquivoCsv))
            {
                MessageBox.Show("Por favor, selecione um arquivo CSV.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(diretorioSaida))
            {
                MessageBox.Show("Por favor, selecione um diretório de saída.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string nomeArquivo = Path.GetFileNameWithoutExtension(arquivoCsv);
                string extensao = Path.GetExtension(arquivoCsv);

                using (StreamReader reader = new StreamReader(arquivoCsv))
                {
                    string cabecalho = reader.ReadLine(); // Ler cabeçalho

                    int numeroArquivo = 1;
                    int contadorLinhas = 0;
                    string arquivoSaida = Path.Combine(diretorioSaida, $"{nomeArquivo}_{numeroArquivo}{extensao}");
                    StreamWriter writer = new StreamWriter(arquivoSaida);

                    writer.WriteLine(cabecalho); // Escrever cabeçalho no primeiro arquivo

                    while (!reader.EndOfStream)
                    {
                        string linha = reader.ReadLine();
                        writer.WriteLine(linha);
                        contadorLinhas++;

                        if (contadorLinhas >= tamanhoMaximoLinhas)
                        {
                            writer.Close();
                            numeroArquivo++;
                            arquivoSaida = Path.Combine(diretorioSaida, $"{nomeArquivo}_{numeroArquivo}{extensao}");
                            writer = new StreamWriter(arquivoSaida);
                            writer.WriteLine(cabecalho); // Escrever cabeçalho no novo arquivo
                            contadorLinhas = 0;
                        }
                    }

                    writer.Close();
                }

                MessageBox.Show("Arquivos divididos com sucesso!", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao dividir o arquivo CSV: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelecionarDiretorio_Click_1(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Selecione o diretório de destino para os arquivos divididos.";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    txtDiretorioSaida.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

        private void btnVoltarInicio_Click(object sender, EventArgs e)
        {
            // Fecha o formulário atual e mostra o FormInicio
            this.Close(); // Fecha o formulário atual
            FormInicio formInicio = new FormInicio();
            formInicio.Show();
        }
    }
}
