using System;
using System.Collections.Generic;
using System.Text;

namespace FolhaPagamento.Domain.Entities
{
    public class Desenvolvedor : Funcionario
    {
        override public decimal CalcularSalarioFinal(decimal salarioBase)
        {
            return salarioBase + (salarioBase * 0.10m);
        }
    }
}
