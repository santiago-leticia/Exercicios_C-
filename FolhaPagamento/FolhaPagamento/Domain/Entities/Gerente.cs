using System;
using System.Collections.Generic;
using System.Text;

namespace FolhaPagamento.Domain.Entities
{
    internal class Gerente : Funcionario
    {
        override public decimal CalcularSalarioFinal(decimal salarioBase)
        {
            return salarioBase + (salarioBase * 0.20m);
        }
    }
}
