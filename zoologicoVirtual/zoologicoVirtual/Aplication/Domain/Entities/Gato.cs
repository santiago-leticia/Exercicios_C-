using System;
using System.Collections.Generic;
using System.Text;

namespace zoologicoVirtual.Aplication.Domain.Entities
{
    public class Gato : Animal
    {
        public Gato(string nome) 
            : base(nome)
        {

        }

        override public void EmitirSom()
        {
            Console.WriteLine("Miau Miau");
        }
    }
}
