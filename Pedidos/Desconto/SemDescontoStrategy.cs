using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Desconto
{
    public class SemDescontoStrategy : IDescontoStrategy
    {
        public decimal CalculaDesconto(decimal subtotal) => 0m;

    }
}
