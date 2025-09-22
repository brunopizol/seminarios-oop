using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.Pedidos.Desconto
{
    public interface IDescontoStrategy
    {
        decimal CalculaDesconto(decimal subtotal);

    }
}
