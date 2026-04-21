namespace Divisor_CSV
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCaminhoArquivo = new System.Windows.Forms.TextBox();
            this.btnSelecionarArquivo = new System.Windows.Forms.Button();
            this.btnIniciarDivisao = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSelecionarDiretorio = new System.Windows.Forms.Button();
            this.txtDiretorioSaida = new System.Windows.Forms.TextBox();
            this.btnVoltarInicio = new System.Windows.Forms.Button();
            this.txtTamanhoMaximoLinhas = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 207);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecione tamanho maximo de linhas por arquivo";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Selecione o arquivo CSV";
            // 
            // txtCaminhoArquivo
            // 
            this.txtCaminhoArquivo.Location = new System.Drawing.Point(46, 74);
            this.txtCaminhoArquivo.Name = "txtCaminhoArquivo";
            this.txtCaminhoArquivo.Size = new System.Drawing.Size(223, 22);
            this.txtCaminhoArquivo.TabIndex = 2;
            // 
            // btnSelecionarArquivo
            // 
            this.btnSelecionarArquivo.Location = new System.Drawing.Point(275, 74);
            this.btnSelecionarArquivo.Name = "btnSelecionarArquivo";
            this.btnSelecionarArquivo.Size = new System.Drawing.Size(159, 23);
            this.btnSelecionarArquivo.TabIndex = 3;
            this.btnSelecionarArquivo.Text = "Selecionar Arquivo...";
            this.btnSelecionarArquivo.UseVisualStyleBackColor = true;
            this.btnSelecionarArquivo.Click += new System.EventHandler(this.btnSelecionarArquivo_Click);
            // 
            // btnIniciarDivisao
            // 
            this.btnIniciarDivisao.Location = new System.Drawing.Point(275, 270);
            this.btnIniciarDivisao.Name = "btnIniciarDivisao";
            this.btnIniciarDivisao.Size = new System.Drawing.Size(194, 58);
            this.btnIniciarDivisao.TabIndex = 4;
            this.btnIniciarDivisao.Text = "Iniciar divisão do arquivo";
            this.btnIniciarDivisao.UseVisualStyleBackColor = true;
            this.btnIniciarDivisao.Click += new System.EventHandler(this.btnIniciarDivisao_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(251, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Escolhe a pasta de destino dos arquivos";
            // 
            // btnSelecionarDiretorio
            // 
            this.btnSelecionarDiretorio.Location = new System.Drawing.Point(275, 149);
            this.btnSelecionarDiretorio.Name = "btnSelecionarDiretorio";
            this.btnSelecionarDiretorio.Size = new System.Drawing.Size(150, 23);
            this.btnSelecionarDiretorio.TabIndex = 7;
            this.btnSelecionarDiretorio.Text = "Selecionar Pasta...";
            this.btnSelecionarDiretorio.UseVisualStyleBackColor = true;
            this.btnSelecionarDiretorio.Click += new System.EventHandler(this.btnSelecionarDiretorio_Click_1);
            // 
            // txtDiretorioSaida
            // 
            this.txtDiretorioSaida.Location = new System.Drawing.Point(46, 150);
            this.txtDiretorioSaida.Name = "txtDiretorioSaida";
            this.txtDiretorioSaida.Size = new System.Drawing.Size(232, 22);
            this.txtDiretorioSaida.TabIndex = 8;
            // 
            // btnVoltarInicio
            // 
            this.btnVoltarInicio.Location = new System.Drawing.Point(712, 12);
            this.btnVoltarInicio.Name = "btnVoltarInicio";
            this.btnVoltarInicio.Size = new System.Drawing.Size(123, 49);
            this.btnVoltarInicio.TabIndex = 9;
            this.btnVoltarInicio.Text = "Voltar ao Inicio";
            this.btnVoltarInicio.UseVisualStyleBackColor = true;
            this.btnVoltarInicio.Click += new System.EventHandler(this.btnVoltarInicio_Click);
            // 
            // txtTamanhoMaximoLinhas
            // 
            this.txtTamanhoMaximoLinhas.Location = new System.Drawing.Point(46, 226);
            this.txtTamanhoMaximoLinhas.Name = "txtTamanhoMaximoLinhas";
            this.txtTamanhoMaximoLinhas.Size = new System.Drawing.Size(91, 22);
            this.txtTamanhoMaximoLinhas.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 480);
            this.Controls.Add(this.txtTamanhoMaximoLinhas);
            this.Controls.Add(this.btnVoltarInicio);
            this.Controls.Add(this.txtDiretorioSaida);
            this.Controls.Add(this.btnSelecionarDiretorio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnIniciarDivisao);
            this.Controls.Add(this.btnSelecionarArquivo);
            this.Controls.Add(this.txtCaminhoArquivo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Divisor CSV";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCaminhoArquivo;
        private System.Windows.Forms.Button btnSelecionarArquivo;
        private System.Windows.Forms.Button btnIniciarDivisao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSelecionarDiretorio;
        private System.Windows.Forms.TextBox txtDiretorioSaida;
        private System.Windows.Forms.Button btnVoltarInicio;
        private System.Windows.Forms.TextBox txtTamanhoMaximoLinhas;
    }
}

