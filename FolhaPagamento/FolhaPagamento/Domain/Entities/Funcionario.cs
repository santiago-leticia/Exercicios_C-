using System;
using System.Collections.Generic;
using System.Text;

namespace FolhaPagamento.Domain.Entities
{
    public abstract class Funcionario
    {
        private string nome {  get; set; }

        private decimal SalarioBase {  get; set; }

        public abstract decimal CalcularSalarioFinal(decimal salarioBase);
    }
}
