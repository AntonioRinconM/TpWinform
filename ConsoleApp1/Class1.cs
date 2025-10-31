using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Funciones
    {
        static Random Random = new Random();

        public int GirarDado(int dado)
        {
            int numero = 0;
            int resultado = 0;
            for (int i = 0; i <= dado; i++)
            {
                numero = Random.Next(1, dado + 1);
                Console.Write($"\r{numero}");
                Thread.Sleep(500);
            };
            numero = Random.Next(1, dado + 1);
            Console.WriteLine($"\rsacaste un {numero}");
            return resultado;
        }
    }
}
