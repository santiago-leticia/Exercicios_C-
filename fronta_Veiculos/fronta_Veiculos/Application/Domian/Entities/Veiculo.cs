using System;
using System.Collections.Generic;
using System.Text;

namespace fronta_Veiculos.Application.Domian.Entities
{
    public abstract class Veiculo
    {
        private string Marca { get; set; }
        private string Modelo { get; set; }

        public abstract string Mover();

    }
}
