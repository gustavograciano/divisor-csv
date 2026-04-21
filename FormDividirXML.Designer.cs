namespace Divisor_CSV
{
    partial class FormDividirXML
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSelecionarPastaOrigem = new System.Windows.Forms.Button();
            this.btnSelecionarPastaDestino = new System.Windows.Forms.Button();
            this.txtPastaOrigem = new System.Windows.Forms.TextBox();
            this.txtPastaDestino = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDividirXML = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnVoltarInicio = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSelecionarPastaOrigem
            // 
            this.btnSelecionarPastaOrigem.Location = new System.Drawing.Point(378, 135);
            this.btnSelecionarPastaOrigem.Name = "btnSelecionarPastaOrigem";
            this.btnSelecionarPastaOrigem.Size = new System.Drawing.Size(223, 23);
            this.btnSelecionarPastaOrigem.TabIndex = 0;
            this.btnSelecionarPastaOrigem.Text = "Selecionar pasta origem...";
            this.btnSelecionarPastaOrigem.UseVisualStyleBackColor = true;
            this.btnSelecionarPastaOrigem.Click += new System.EventHandler(this.btnSelecionarPastaOrigem_Click);
            // 
            // btnSelecionarPastaDestino
            // 
            this.btnSelecionarPastaDestino.Location = new System.Drawing.Point(378, 233);
            this.btnSelecionarPastaDestino.Name = "btnSelecionarPastaDestino";
            this.btnSelecionarPastaDestino.Size = new System.Drawing.Size(223, 23);
            this.btnSelecionarPastaDestino.TabIndex = 1;
            this.btnSelecionarPastaDestino.Text = "Selecionar pasta destino...";
            this.btnSelecionarPastaDestino.UseVisualStyleBackColor = true;
            this.btnSelecionarPastaDestino.Click += new System.EventHandler(this.btnSelecionarPastaDestino_Click);
            // 
            // txtPastaOrigem
            // 
            this.txtPastaOrigem.Location = new System.Drawing.Point(57, 135);
            this.txtPastaOrigem.Name = "txtPastaOrigem";
            this.txtPastaOrigem.Size = new System.Drawing.Size(315, 22);
            this.txtPastaOrigem.TabIndex = 2;
            // 
            // txtPastaDestino
            // 
            this.txtPastaDestino.Location = new System.Drawing.Point(57, 233);
            this.txtPastaDestino.Name = "txtPastaDestino";
            this.txtPastaDestino.Size = new System.Drawing.Size(315, 22);
            this.txtPastaDestino.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Pasta Origem:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(54, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Pasta Destino:";
            // 
            // btnDividirXML
            // 
            this.btnDividirXML.Location = new System.Drawing.Point(320, 332);
            this.btnDividirXML.Name = "btnDividirXML";
            this.btnDividirXML.Size = new System.Drawing.Size(119, 41);
            this.btnDividirXML.TabIndex = 6;
            this.btnDividirXML.Text = "Iniciar divisão";
            this.btnDividirXML.UseVisualStyleBackColor = true;
            this.btnDividirXML.Click += new System.EventHandler(this.btnDividirXML_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(347, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Dividir XML";
            // 
            // btnVoltarInicio
            // 
            this.btnVoltarInicio.Location = new System.Drawing.Point(672, 12);
            this.btnVoltarInicio.Name = "btnVoltarInicio";
            this.btnVoltarInicio.Size = new System.Drawing.Size(116, 39);
            this.btnVoltarInicio.TabIndex = 8;
            this.btnVoltarInicio.Text = "Voltar ao Inicio";
            this.btnVoltarInicio.UseVisualStyleBackColor = true;
            this.btnVoltarInicio.Click += new System.EventHandler(this.btnVoltarInicio_Click);
            // 
            // FormDividirXML
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVoltarInicio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnDividirXML);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPastaDestino);
            this.Controls.Add(this.txtPastaOrigem);
            this.Controls.Add(this.btnSelecionarPastaDestino);
            this.Controls.Add(this.btnSelecionarPastaOrigem);
            this.Name = "FormDividirXML";
            this.Text = "FormDividirXML";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelecionarPastaOrigem;
        private System.Windows.Forms.Button btnSelecionarPastaDestino;
        private System.Windows.Forms.TextBox txtPastaOrigem;
        private System.Windows.Forms.TextBox txtPastaDestino;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDividirXML;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnVoltarInicio;
    }
}