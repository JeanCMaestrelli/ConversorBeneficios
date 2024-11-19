using ConversorBeneficios.Controller;
using ConversorBeneficios.DTO;
using Microsoft.VisualBasic.Logging;
using System.Diagnostics;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConversorBeneficios
{
    public partial class Conversor : Form
    {
        public Conversor()
        {
            InitializeComponent();
        }

        private void btn_ArqEntrada_Click(object sender, EventArgs e)
        {
            OpenFileDialog pasta = new();
            pasta.Title = "Selecione o Arquivo para Converter.";
            pasta.RestoreDirectory = true;
            if (pasta.ShowDialog() == DialogResult.OK)
            {
                txt_Arquivo.Text = pasta.FileName;
            }
            pasta.Dispose();
        }

        private void btn_ArqSaida_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog pasta = new();
            pasta.UseDescriptionForTitle = true;
            pasta.ShowNewFolderButton = true;

            if (pasta.ShowDialog() == DialogResult.OK)
            {
                txt_Destino.Text = pasta.SelectedPath;
            }
            pasta.Dispose();
        }

        private void btn_Converter_Click(object sender, EventArgs e)
        {
            if (txt_Arquivo.Text == "" || txt_Destino.Text == "")
            {
                MessageBox.Show("Verifique se os diretorios de origem e destino estão preenchidos", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txt_DataPagamento.Text == "")
            {
                MessageBox.Show("Preencha a data de pagamento.", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txt_Evento.Text == "")
            {
                MessageBox.Show("Preencha o código do evento.", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txt_EventoDepend.Text == "")
            {
                MessageBox.Show("Preencha o código do evento do dependente.", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                var caminhoArquivo = txt_Arquivo.Text;
                var Destino = txt_Destino.Text + "\\LayoutImportRMLabore_" + DateTime.Now.ToString("dd-MM-yyyy_HHmm") + ".txt";
                var dataPagamento = txt_DataPagamento.Text.Replace("/", "").Trim();
                var Evento = txt_Evento.Text.Trim();
                var EventoDepend = txt_EventoDepend.Text.Trim();

                List<ArqEntradaDTO> Dados = ConversorLayout.LerArquivoTxt(caminhoArquivo);

                if (Dados.Count > 0)
                {
                    var result = ConversorLayout.EscreverNovoArquivo(Destino, dataPagamento, Evento, EventoDepend, Dados);
                    if (result.Item1)
                    {
                        System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
                        startInfo.FileName = "notepad.exe";
                        startInfo.Arguments = Destino;

                        DialogResult dialogResult = MessageBox.Show(result.Item2 + " Deseja abrir o log?", "Conversão de Arquivo",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (dialogResult == DialogResult.Yes)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(startInfo);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message, "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(result.Item2, "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Arquivo com layout ou dados incorretos.", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
