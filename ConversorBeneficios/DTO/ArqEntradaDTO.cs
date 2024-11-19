using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConversorBeneficios.DTO
{
    public class ArqEntradaDTO
    {
        public string? Fl { get; set; }
        public string? Set { get; set; }
        public string? Mat { get; set; }
        public string? Cpf { get; set; }
        public string? T { get; set; }
        public string? Nome { get; set; }
        public string? Cartao { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subsidio { get; set; }
        public decimal? Taxa { get; set; }
        public decimal? SegundaVia { get; set; }
        public decimal? Comp { get; set; }
        public decimal? Premio { get; set; }
        public decimal? Desc { get; set; }

    }
}
