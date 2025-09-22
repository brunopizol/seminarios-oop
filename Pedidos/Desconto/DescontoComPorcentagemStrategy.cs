using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Desconto
{
    internal class DescontoComPorcentagemStrategy : IDescontoStrategy
    {
        private readonly decimal _percentage;
        public DescontoComPorcentagemStrategy(decimal percentage) => _percentage = percentage;
        public decimal CalculaDesconto(decimal subtotal) => subtotal * _percentage;
    }
}
