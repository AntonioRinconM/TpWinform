using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{ 
        public struct Personaje
        {
            public int id;
            public string nombre;
            public int dado;
            public int vida;

            public Personaje(int id, string nombre, int dado, int vida)
            {
            id = id;
            nombre = nombre;
            dado = dado;
            vida = vida;
            }
        }
}
