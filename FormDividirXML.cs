using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Divisor_CSV
{
    public partial class FormDividirXML : Form
    {
        private string sourceFolder = ""; // Diretório de origem
        private string destinationFolder = ""; // Diretório de destino

        public FormDividirXML()
        {
            InitializeComponent();
        }

        private void btnSelecionarPastaOrigem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Selecione a pasta de origem dos arquivos XML.";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    sourceFolder = folderBrowserDialog.SelectedPath;
                    txtPastaOrigem.Text = sourceFolder;
                }
            }
        }

        private void btnSelecionarPastaDestino_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Selecione a pasta de destino para os arquivos XML.";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    destinationFolder = folderBrowserDialog.SelectedPath;
                    txtPastaDestino.Text = destinationFolder;
                }
            }
        }

        private void btnDividirXML_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(sourceFolder) || string.IsNullOrEmpty(destinationFolder))
                {
                    MessageBox.Show("Por favor, selecione o diretório de origem e o diretório de destino.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!Directory.Exists(sourceFolder))
                {
                    MessageBox.Show($"O diretório de origem especificado ({sourceFolder}) não existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                    MessageBox.Show($"Pasta de destino criada em: {destinationFolder}", "Pasta Criada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"A pasta de destino {destinationFolder} já existe.", "Pasta Existente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                var xmlFiles = Directory.GetFiles(sourceFolder, "*.xml", SearchOption.AllDirectories);
                int filesPerFolder = 3000;
                int folderCount = 0;

                foreach (string xmlFile in xmlFiles)
                {
                    if (folderCount % filesPerFolder == 0)
                    {
                        string currentFolder = Path.Combine(destinationFolder, $"pasta_{(folderCount / filesPerFolder) + 1}");

                        if (!Directory.Exists(currentFolder))
                        {
                            Directory.CreateDirectory(currentFolder);
                        }
                    }

                    string sourcePath = xmlFile;
                    string destinationPath = Path.Combine(destinationFolder, $"pasta_{(folderCount / filesPerFolder) + 1}", Path.GetFileName(xmlFile));

                    try
                    {
                        File.Move(sourcePath, destinationPath);
                        folderCount++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao mover arquivo {xmlFile}: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                MessageBox.Show($"{folderCount} arquivos foram distribuídos em pastas menores.", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Compactar cada pasta de arquivos XML em um arquivo ZIP
                var subfolders = Directory.GetDirectories(destinationFolder);

                foreach (string subfolder in subfolders)
                {
                    string zipFileName = $"{subfolder}.zip";

                    try
                    {
                        ZipFile.CreateFromDirectory(subfolder, zipFileName);
                        MessageBox.Show($"Pasta {subfolder} compactada para {zipFileName}.", "Compactação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao compactar pasta {subfolder}: {ex.Message}", "Erro de Compactação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao dividir e compactar arquivos XML: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
