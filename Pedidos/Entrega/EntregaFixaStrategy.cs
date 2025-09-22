using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Entrega
{
    public class EntregaFixaStrategy : IEntregaStrategy
    {
        private readonly decimal _valor;
        public EntregaFixaStrategy(decimal valor) => _valor = valor;

        public decimal CalculaEntrega(decimal subtotal)=> _valor;
    }
}
