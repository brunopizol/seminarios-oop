using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.hamburgueria
{
    public class Hamburguer
    {
        public int Pao { get; set; }
        public Carne Carne { get; set; }

        public void AdicionarPao(int quantidade)
        {
            Pao += quantidade;
        }   

        public void AdicionarCarne(Carne tipoCarne)
        {
            Carne = tipoCarne;
        }
        public void MostrarDetalhes()
        {
            Console.WriteLine($"Hambúrguer com {Pao} pão(s) e carne de {Carne}");
        }
    }
}
