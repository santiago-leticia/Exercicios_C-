using System;
using System.Collections.Generic;
using System.Text;

namespace lojaProdutos.Application.Domain.Entities
{
    public class ProdutoEletrinico : Produto
    {
        override public decimal CalcularDesconto(int precoBase)
        {
            return precoBase * 0.10m;
        }
    }
}
