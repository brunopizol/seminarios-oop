using OrientacaoAObjetos.Pedidos.Desconto;
using OrientacaoAObjetos.Pedidos.Entrega;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos
{
    public class Pedido
    {
        public IReadOnlyList<Product> Produtos { get; }
        private readonly IDescontoStrategy _descontoStrategy;
        private readonly IEntregaStrategy _entregaStrategy;

        public Pedido(IEnumerable<Product> produtos, IDescontoStrategy descontoStrategy, IEntregaStrategy entregaStrategy)
        {
            Produtos = produtos.ToList();
            _descontoStrategy = descontoStrategy;
            _entregaStrategy = entregaStrategy;
        }

        public decimal Subtotal() => Produtos.Sum(p => p.Price);
        public decimal Desconto() => _descontoStrategy.CalculaDesconto(Subtotal());
        public decimal Entrega() => _entregaStrategy.CalculaEntrega(Subtotal());
        public decimal Total() => Subtotal() - Desconto() + Entrega();
    }
}
