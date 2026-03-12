using System;
using System.Collections.Generic;
using System.Text;

namespace FolhaPagamento.Domain.Entities
{
    public class Estagiario : Funcionario
    {
        override public decimal CalcularSalarioFinal(decimal salarioBase)
        {
            return salarioBase + 150.00m;
        }
    }
}
