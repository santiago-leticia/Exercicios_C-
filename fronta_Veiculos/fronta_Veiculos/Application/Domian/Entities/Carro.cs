using System;
using System.Collections.Generic;
using System.Text;

namespace fronta_Veiculos.Application.Domian.Entities
{
    public class Carro : Veiculo
    {
        override public string Mover()
        {
            return "A moto esta acelerando em 2 rodas";
        }
    }
}
