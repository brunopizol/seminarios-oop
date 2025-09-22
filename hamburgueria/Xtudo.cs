using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.hamburgueria
{
    public class Xtudo : Hamburguer
    {
        public int Bacon { get; set; }
        public int Ovo { get; set; }
        public int Alface { get; set; }
        public int Tomate { get; set; }

        public void AdicionarBacon(int quantidade)
        {
            Bacon += quantidade;
        }
        public void AdicionarOvo(int quantidade)
        {
            Ovo += quantidade;
        }
        public void AdicionarAlface(int quantidade)
        {
            Alface += quantidade;
        }
        public void AdicionarTomate(int quantidade)
        {
            Tomate += quantidade;
        }
        public new void MostrarDetalhes()
        {
            base.MostrarDetalhes();
            Console.WriteLine($"Adicional de {Bacon} bacon(s) e {Ovo} ovo(s)");
        }
    }
}
