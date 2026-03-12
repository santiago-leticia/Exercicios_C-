using System;
using System.Collections.Generic;
using System.Text;

namespace zoologicoVirtual.Aplication.Domain.Entities
{
    internal class Cachorro : Animal
    {
        public Cachorro(string nome) 
            : base(nome)
        {

        }

        override public void EmitirSom()
        {
            Console.WriteLine("Au Au");
        }
    }
}
