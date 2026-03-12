using System;
using System.Collections.Generic;
using System.Text;

namespace lojaProdutos.Application.Domain.Entities
{
    public abstract class Produto
    {
        private string nome { get; set; }
        private decimal PrecoBase { get; set {
                if (PrecoBase < 0)
                    PrecoBase = 0;
            } 
        }
        public abstract decimal CalcularDesconto(int precoBase);

    }
}
