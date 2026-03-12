using System;
using System.Collections.Generic;
using System.Text;

namespace zoologicoVirtual.Aplication.Domain.Entities
{
    public class Animal
    {
        private string Nome { get; set; }


        public Animal(string nome) {
            Nome = nome;
        }


        public virtual void EmitirSom()
        {
        }
    }
}
