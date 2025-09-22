using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.hamburgueria
{
    public class CheeseBurguer : Hamburguer
    {
        public int Queijo { get; set; }
        public void AdicionarQueijo(int quantidade)
        {
            Queijo += quantidade;
        }
        public new void MostrarDetalhes()
        {
            base.MostrarDetalhes();
            Console.WriteLine($"Adicional de {Queijo} queijo(s)");
        }
    }
}
