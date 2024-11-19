namespace ConversorBeneficios
{
    partial class Conversor
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_Arquivo = new TextBox();
            txt_Destino = new TextBox();
            txt_DataPagamento = new DateTimePicker();
            btn_Converter = new Button();
            btn_ArqSaida = new Button();
            btn_ArqEntrada = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txt_Evento = new TextBox();
            label5 = new Label();
            txt_EventoDepend = new TextBox();
            SuspendLayout();
            // 
            // txt_Arquivo
            // 
            txt_Arquivo.Location = new Point(12, 32);
            txt_Arquivo.Name = "txt_Arquivo";
            txt_Arquivo.Size = new Size(364, 23);
            txt_Arquivo.TabIndex = 0;
            // 
            // txt_Destino
            // 
            txt_Destino.Location = new Point(12, 90);
            txt_Destino.Name = "txt_Destino";
            txt_Destino.Size = new Size(364, 23);
            txt_Destino.TabIndex = 1;
            // 
            // txt_DataPagamento
            // 
            txt_DataPagamento.Format = DateTimePickerFormat.Short;
            txt_DataPagamento.Location = new Point(13, 151);
            txt_DataPagamento.Name = "txt_DataPagamento";
            txt_DataPagamento.Size = new Size(133, 23);
            txt_DataPagamento.TabIndex = 3;
            // 
            // btn_Converter
            // 
            btn_Converter.Location = new Point(12, 203);
            btn_Converter.Name = "btn_Converter";
            btn_Converter.Size = new Size(462, 35);
            btn_Converter.TabIndex = 4;
            btn_Converter.Text = "Converter";
            btn_Converter.UseVisualStyleBackColor = true;
            btn_Converter.Click += btn_Converter_Click;
            // 
            // btn_ArqSaida
            // 
            btn_ArqSaida.Location = new Point(382, 88);
            btn_ArqSaida.Name = "btn_ArqSaida";
            btn_ArqSaida.Size = new Size(92, 27);
            btn_ArqSaida.TabIndex = 5;
            btn_ArqSaida.Text = "Selecionar";
            btn_ArqSaida.UseVisualStyleBackColor = true;
            btn_ArqSaida.Click += btn_ArqSaida_Click;
            // 
            // btn_ArqEntrada
            // 
            btn_ArqEntrada.Location = new Point(382, 31);
            btn_ArqEntrada.Name = "btn_ArqEntrada";
            btn_ArqEntrada.Size = new Size(92, 25);
            btn_ArqEntrada.TabIndex = 6;
            btn_ArqEntrada.Text = "Selecionar";
            btn_ArqEntrada.UseVisualStyleBackColor = true;
            btn_ArqEntrada.Click += btn_ArqEntrada_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 14);
            label1.Name = "label1";
            label1.Size = new Size(201, 15);
            label1.TabIndex = 7;
            label1.Text = "Selecione o Arquivo a ser Convertido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 72);
            label2.Name = "label2";
            label2.Size = new Size(140, 15);
            label2.TabIndex = 8;
            label2.Text = "Selecione a Pasta Destino";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 133);
            label3.Name = "label3";
            label3.Size = new Size(111, 15);
            label3.TabIndex = 9;
            label3.Text = "Data de Pagamento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(180, 133);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 10;
            label4.Text = "Evento";
            // 
            // txt_Evento
            // 
            txt_Evento.Location = new Point(180, 151);
            txt_Evento.MaxLength = 4;
            txt_Evento.Name = "txt_Evento";
            txt_Evento.Size = new Size(133, 23);
            txt_Evento.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(341, 133);
            label5.Name = "label5";
            label5.Size = new Size(110, 15);
            label5.TabIndex = 12;
            label5.Text = "Evento Dependente";
            // 
            // txt_EventoDepend
            // 
            txt_EventoDepend.Location = new Point(341, 151);
            txt_EventoDepend.MaxLength = 4;
            txt_EventoDepend.Name = "txt_EventoDepend";
            txt_EventoDepend.Size = new Size(133, 23);
            txt_EventoDepend.TabIndex = 11;
            // 
            // Conversor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(486, 250);
            Controls.Add(label5);
            Controls.Add(txt_EventoDepend);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_ArqEntrada);
            Controls.Add(btn_ArqSaida);
            Controls.Add(btn_Converter);
            Controls.Add(txt_DataPagamento);
            Controls.Add(txt_Evento);
            Controls.Add(txt_Destino);
            Controls.Add(txt_Arquivo);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "Conversor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Conversor Benefícios";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_Arquivo;
        private TextBox txt_Destino;
        private DateTimePicker txt_DataPagamento;
        private Button btn_Converter;
        private Button btn_ArqSaida;
        private Button btn_ArqEntrada;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txt_Evento;
        private Label label5;
        private TextBox txt_EventoDepend;
    }
}
