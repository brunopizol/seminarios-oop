using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Entrega
{
    public interface IEntregaStrategy
    {
        decimal CalculaEntrega(decimal subtotal);

    }
}
