namespace Divisor_CSV
{
    partial class FormInicio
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
            this.btnDividirCSV = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDividirXML = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDividirCSV
            // 
            this.btnDividirCSV.Location = new System.Drawing.Point(161, 225);
            this.btnDividirCSV.Name = "btnDividirCSV";
            this.btnDividirCSV.Size = new System.Drawing.Size(157, 77);
            this.btnDividirCSV.TabIndex = 0;
            this.btnDividirCSV.Text = "Dividir CSV";
            this.btnDividirCSV.UseVisualStyleBackColor = true;
            this.btnDividirCSV.Click += new System.EventHandler(this.btnDividirCSV_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(274, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Selecione o Processo desejado:";
            // 
            // btnDividirXML
            // 
            this.btnDividirXML.Location = new System.Drawing.Point(452, 225);
            this.btnDividirXML.Name = "btnDividirXML";
            this.btnDividirXML.Size = new System.Drawing.Size(157, 77);
            this.btnDividirXML.TabIndex = 2;
            this.btnDividirXML.Text = "Dividir XML";
            this.btnDividirXML.UseVisualStyleBackColor = true;
            this.btnDividirXML.Click += new System.EventHandler(this.btnDividirXML_Click_1);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDividirXML);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDividirCSV);
            this.Name = "FormInicio";
            this.Text = "FormInicio";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDividirCSV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDividirXML;
    }
}