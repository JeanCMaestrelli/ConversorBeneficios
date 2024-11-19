using ConversorBeneficios.Context;
using ConversorBeneficios.DTO;
using Dapper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms.VisualStyles;

namespace ConversorBeneficios.Controller
{
    public static class ConversorLayout
    {
        public static List<ArqEntradaDTO> LerArquivoTxt(string caminhoArquivo)
        {
            var arquivo = new List<ArqEntradaDTO>();

            try
            {
                var linhas = File.ReadAllLines(caminhoArquivo);
                int inicio = 0;
                int fim = 0;
                int x = 0;

                foreach (var linha in linhas)
                {
                    if (inicio == 0 && linha.Contains("------------------------------------------------------------------------"))
                    {
                        inicio = x + 2;
                    }
                    else
                    {
                        if (fim == 0 && linha.Contains("------------------------------------------------------------------------"))
                        {
                            fim = x - 1;
                            break;
                        }
                    }
                    x++;
                }

                for (int i = inicio; i <= fim; i++)
                {
                    var linha = linhas[i];
                    if (linha.Length < 100) continue; // Ignora linhas inválidas

                    var ArqEntradaDTO = new ArqEntradaDTO();

                    ArqEntradaDTO.Fl = linha.Substring(0, 3).Trim();
                    ArqEntradaDTO.Set = linha.Substring(3, 11).Trim();
                    ArqEntradaDTO.Mat = linha.Substring(14, 11).Trim();
                    ArqEntradaDTO.Cpf = linha.Substring(25, 11).Trim();
                    ArqEntradaDTO.T = linha.Substring(37, 1).Trim();
                    ArqEntradaDTO.Nome = linha.Substring(38, 16).Trim();
                    ArqEntradaDTO.Cartao = linha.Substring(55, 13).Trim();
                    ArqEntradaDTO.Total = decimal.Parse(linha.Substring(70, 15).Trim());
                    ArqEntradaDTO.Subsidio = decimal.Parse(linha.Substring(85, 10).Trim());
                    ArqEntradaDTO.Taxa = decimal.Parse(linha.Substring(95, 8).Trim());
                    ArqEntradaDTO.SegundaVia = decimal.Parse(linha.Substring(103, 8).Trim());
                    ArqEntradaDTO.Comp = decimal.Parse(linha.Substring(111, 10).Trim());
                    ArqEntradaDTO.Premio = decimal.Parse(linha.Substring(121, 10).Trim());
                    ArqEntradaDTO.Desc = decimal.Parse(linha.Substring(131, linha.Length - 131).Trim());

                    arquivo.Add(ArqEntradaDTO);
                }

                return arquivo;
            }
            catch 
            {
                return arquivo;
            }
        }

        public static Tuple<bool,string> EscreverNovoArquivo(string caminhoArquivo,string Data,string Evento, string EventoDepend, List<ArqEntradaDTO> pessoas)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(caminhoArquivo))
                {
                    //writer.WriteLine("Mat \t Data \t Evento \t Hora \t Total \t Comp \t Desc");
                    foreach (var pessoa in pessoas)
                    {
                        //writer.WriteLine($"{pessoa.Mat}\t{Data}\t{Evento}\t000:00\t" +
                        //    $"{pessoa.Total}\t{pessoa.Comp}\t{pessoa.Desc}\tN\tN");
                        if(pessoa.Mat == "0")
                        {
                            var result = BuscarDependente(pessoa.Cpf);
                            if (result.Item1 == false)
                                return new Tuple<bool, string>(false, result.Item3);

                            pessoa.Mat = result.Item2.Chapa;
                        }
                        

                        writer.WriteLine($"{pessoa.Mat}\t{Data}\t{Evento}\t000:00\t" +
                            $"0,00\t0,00\t{pessoa.Desc}\tN\tN");
                    }

                    writer.Close();

                    return new Tuple<bool, string>(true, "Arquivo convertido com sucesso!!!");
                }
            }
            catch(Exception ex) 
            {
                return new Tuple<bool, string>(false, $"Erro ao converter arquivo: \n\n {ex.Message}");
            }
        }

        public static Tuple<bool, PessoaDTO, string> BuscarDependente(string cpf)
        {
            var query = "select pfunc.codcoligada,pfunc.chapa,ppessoa.nome from pfunc,ppessoa " +
                "where pfunc.codpessoa = ppessoa.codigo and " +
                $"cpf = '{cpf}'";

            DapperContext _context = new();
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Query<PessoaDTO>(query);

                    connection.Close();

                    var pessoa = result.FirstOrDefault();

                    if (pessoa != null)
                        if (pessoa.Chapa != null && pessoa.Chapa != "")
                            return new Tuple<bool, PessoaDTO, string>(true, pessoa,"");
                        else
                            return new Tuple<bool, PessoaDTO, string>(false, pessoa, "Dependente não encontrado.");
                    else
                        return new Tuple<bool, PessoaDTO, string>(false, new PessoaDTO(), "Dependente não encontrado.");

                }
            }
            catch (Exception ex)
            {
                return new Tuple<bool, PessoaDTO, string>(false, new PessoaDTO(), $"Dependente não encontrado.\n\n {ex.Message}");
            }
        }
    }
}



