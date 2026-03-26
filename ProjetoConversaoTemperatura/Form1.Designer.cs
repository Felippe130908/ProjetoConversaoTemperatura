namespace ProjetoConversaoTemperatura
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
            this.grpEntradas = new System.Windows.Forms.GroupBox();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.lblEntarda = new System.Windows.Forms.Label();
            this.grpEscolha = new System.Windows.Forms.GroupBox();
            this.radKelvinCelsius = new System.Windows.Forms.RadioButton();
            this.radCelsiusKelvin = new System.Windows.Forms.RadioButton();
            this.radFahrenheitCelsius = new System.Windows.Forms.RadioButton();
            this.radCelsiusFahrenheit = new System.Windows.Forms.RadioButton();
            this.lblEscolha = new System.Windows.Forms.Label();
            this.grpSaida = new System.Windows.Forms.GroupBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.grpBotoes = new System.Windows.Forms.GroupBox();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.grpEntradas.SuspendLayout();
            this.grpEscolha.SuspendLayout();
            this.grpSaida.SuspendLayout();
            this.grpBotoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpEntradas
            // 
            this.grpEntradas.Controls.Add(this.txtValor);
            this.grpEntradas.Controls.Add(this.lblEntarda);
            this.grpEntradas.Location = new System.Drawing.Point(22, 23);
            this.grpEntradas.Name = "grpEntradas";
            this.grpEntradas.Size = new System.Drawing.Size(357, 221);
            this.grpEntradas.TabIndex = 0;
            this.grpEntradas.TabStop = false;
            this.grpEntradas.Text = "Entradas de valores:";
            // 
            // txtValor
            // 
            this.txtValor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtValor.Location = new System.Drawing.Point(67, 132);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(200, 20);
            this.txtValor.TabIndex = 1;
            // 
            // lblEntarda
            // 
            this.lblEntarda.AutoSize = true;
            this.lblEntarda.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntarda.Location = new System.Drawing.Point(62, 42);
            this.lblEntarda.Name = "lblEntarda";
            this.lblEntarda.Size = new System.Drawing.Size(222, 50);
            this.lblEntarda.TabIndex = 0;
            this.lblEntarda.Text = "Digite um valor\r\npara CONVERSÃO: ";
            // 
            // grpEscolha
            // 
            this.grpEscolha.Controls.Add(this.radKelvinCelsius);
            this.grpEscolha.Controls.Add(this.radCelsiusKelvin);
            this.grpEscolha.Controls.Add(this.radFahrenheitCelsius);
            this.grpEscolha.Controls.Add(this.radCelsiusFahrenheit);
            this.grpEscolha.Controls.Add(this.lblEscolha);
            this.grpEscolha.Location = new System.Drawing.Point(407, 23);
            this.grpEscolha.Name = "grpEscolha";
            this.grpEscolha.Size = new System.Drawing.Size(381, 221);
            this.grpEscolha.TabIndex = 1;
            this.grpEscolha.TabStop = false;
            this.grpEscolha.Text = "Escolha a conversão:";
            // 
            // radKelvinCelsius
            // 
            this.radKelvinCelsius.AutoSize = true;
            this.radKelvinCelsius.Location = new System.Drawing.Point(221, 171);
            this.radKelvinCelsius.Name = "radKelvinCelsius";
            this.radKelvinCelsius.Size = new System.Drawing.Size(107, 17);
            this.radKelvinCelsius.TabIndex = 4;
            this.radKelvinCelsius.TabStop = true;
            this.radKelvinCelsius.Text = "Kelvin → Celsius ";
            this.radKelvinCelsius.UseVisualStyleBackColor = true;
            // 
            // radCelsiusKelvin
            // 
            this.radCelsiusKelvin.AutoSize = true;
            this.radCelsiusKelvin.Location = new System.Drawing.Point(221, 116);
            this.radCelsiusKelvin.Name = "radCelsiusKelvin";
            this.radCelsiusKelvin.Size = new System.Drawing.Size(107, 17);
            this.radCelsiusKelvin.TabIndex = 3;
            this.radCelsiusKelvin.TabStop = true;
            this.radCelsiusKelvin.Text = "Celsius → Kelvin ";
            this.radCelsiusKelvin.UseVisualStyleBackColor = true;
            // 
            // radFahrenheitCelsius
            // 
            this.radFahrenheitCelsius.AutoSize = true;
            this.radFahrenheitCelsius.Location = new System.Drawing.Point(37, 171);
            this.radFahrenheitCelsius.Name = "radFahrenheitCelsius";
            this.radFahrenheitCelsius.Size = new System.Drawing.Size(128, 17);
            this.radFahrenheitCelsius.TabIndex = 2;
            this.radFahrenheitCelsius.TabStop = true;
            this.radFahrenheitCelsius.Text = "Fahrenheit → Celsius ";
            this.radFahrenheitCelsius.UseVisualStyleBackColor = true;
            // 
            // radCelsiusFahrenheit
            // 
            this.radCelsiusFahrenheit.AutoSize = true;
            this.radCelsiusFahrenheit.Location = new System.Drawing.Point(37, 116);
            this.radCelsiusFahrenheit.Name = "radCelsiusFahrenheit";
            this.radCelsiusFahrenheit.Size = new System.Drawing.Size(128, 17);
            this.radCelsiusFahrenheit.TabIndex = 1;
            this.radCelsiusFahrenheit.TabStop = true;
            this.radCelsiusFahrenheit.Text = "Celsius → Fahrenheit ";
            this.radCelsiusFahrenheit.UseVisualStyleBackColor = true;
            // 
            // lblEscolha
            // 
            this.lblEscolha.AutoSize = true;
            this.lblEscolha.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscolha.Location = new System.Drawing.Point(46, 25);
            this.lblEscolha.Name = "lblEscolha";
            this.lblEscolha.Size = new System.Drawing.Size(264, 50);
            this.lblEscolha.TabIndex = 0;
            this.lblEscolha.Text = "Escolha qual conversão\r\ndeseja realizar: ";
            // 
            // grpSaida
            // 
            this.grpSaida.Controls.Add(this.lblResultado);
            this.grpSaida.Location = new System.Drawing.Point(22, 262);
            this.grpSaida.Name = "grpSaida";
            this.grpSaida.Size = new System.Drawing.Size(357, 176);
            this.grpSaida.TabIndex = 2;
            this.grpSaida.TabStop = false;
            this.grpSaida.Text = "Resultado da Conversão Desejada: ";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(71, 81);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 42);
            this.lblResultado.TabIndex = 0;
            // 
            // grpBotoes
            // 
            this.grpBotoes.Controls.Add(this.btnSair);
            this.grpBotoes.Controls.Add(this.btnLimpar);
            this.grpBotoes.Controls.Add(this.btnCalcular);
            this.grpBotoes.Location = new System.Drawing.Point(407, 262);
            this.grpBotoes.Name = "grpBotoes";
            this.grpBotoes.Size = new System.Drawing.Size(381, 176);
            this.grpBotoes.TabIndex = 3;
            this.grpBotoes.TabStop = false;
            this.grpBotoes.Text = "Botões: ";
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Location = new System.Drawing.Point(264, 64);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(95, 46);
            this.btnSair.TabIndex = 2;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Location = new System.Drawing.Point(144, 64);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(95, 46);
            this.btnLimpar.TabIndex = 1;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCalcular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcular.Location = new System.Drawing.Point(20, 64);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(95, 46);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.grpBotoes);
            this.Controls.Add(this.grpSaida);
            this.Controls.Add(this.grpEscolha);
            this.Controls.Add(this.grpEntradas);
            this.Name = "Form1";
            this.Text = "Conversão de Temperatura";
            this.grpEntradas.ResumeLayout(false);
            this.grpEntradas.PerformLayout();
            this.grpEscolha.ResumeLayout(false);
            this.grpEscolha.PerformLayout();
            this.grpSaida.ResumeLayout(false);
            this.grpSaida.PerformLayout();
            this.grpBotoes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEntradas;
        private System.Windows.Forms.GroupBox grpEscolha;
        private System.Windows.Forms.RadioButton radKelvinCelsius;
        private System.Windows.Forms.RadioButton radCelsiusKelvin;
        private System.Windows.Forms.RadioButton radFahrenheitCelsius;
        private System.Windows.Forms.RadioButton radCelsiusFahrenheit;
        private System.Windows.Forms.Label lblEscolha;
        private System.Windows.Forms.Label lblEntarda;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.GroupBox grpSaida;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.GroupBox grpBotoes;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnSair;
    }
}

