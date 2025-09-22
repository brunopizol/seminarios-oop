using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Entrega
{
    public class CondicionalEntregaGratisStrategy: IEntregaStrategy
{
    private readonly decimal _limiar;
    public CondicionalEntregaGratisStrategy(decimal threshold) => _limiar = threshold;
    public decimal CalculaEntrega(decimal subtotal) =>
        subtotal >= _limiar ? 0m : 10m;
}
}
