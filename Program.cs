// See https://aka.ms/new-console-template for more information
using OrientacaoAObjetos.BixinhoVirtual;
using OrientacaoAObjetos.hamburgueria;
using OrientacaoAObjetos.Pedidos;
using OrientacaoAObjetos.Pedidos.Desconto;
using OrientacaoAObjetos.Pedidos.Entrega;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Exercícios de Orientação a Objetos");
        Console.WriteLine("Exercício Hamburgueria");
        ExibirHamburgueres();
        Console.WriteLine("--------------");
        Console.WriteLine("Exercícios Bixinho virtual");
        BixinhoVirtual();
        Console.WriteLine("--------------");
        Console.WriteLine("Pedidos sem orientação a objetos");
        pedidos();
        Console.WriteLine("--------------");
        Console.WriteLine("Pedidos com orientação a objetos e padroes de projeto");
        PedidosMelhorado();
        Console.WriteLine("--------------");

        void ExibirHamburgueres()
        {
            List<Hamburguer> pedidos = new List<Hamburguer>();
            Hamburguer hamburguer1 = new Hamburguer();
            hamburguer1.AdicionarPao(2);
            hamburguer1.AdicionarCarne(Carne.bovina);
            pedidos.Add(hamburguer1);
            CheeseBurguer cheeseBurguer1 = new CheeseBurguer();
            cheeseBurguer1.AdicionarPao(2);
            cheeseBurguer1.AdicionarCarne(Carne.suina);
            cheeseBurguer1.AdicionarQueijo(1);
            pedidos.Add(cheeseBurguer1);
            Xtudo xtudo1 = new Xtudo();
            xtudo1.AdicionarPao(2);
            xtudo1.AdicionarCarne(Carne.frango);
            xtudo1.AdicionarBacon(2);
            xtudo1.AdicionarOvo(1);
            xtudo1.AdicionarAlface(1);
            xtudo1.AdicionarTomate(1);
            pedidos.Add(xtudo1);
            foreach (var pedido in pedidos)
            {
                pedido.MostrarDetalhes();
                Console.WriteLine("-----------------------");
            }
        }

        void BixinhoVirtual()
        {
            Pokemon pikachu = new Pokemon();
            Console.WriteLine("Digite o nome do seu Pokémon:");
            string nome = Console.ReadLine();
            pikachu.AlterarNome(nome);
            Console.WriteLine("Digite a classe do seu Pokémon:");
            string classe = Console.ReadLine();
            pikachu.AlterarClasse(classe);
            pikachu.Nascer();
            var random = new Random();
            while (pikachu.Estado)
            {
                int acao = random.Next(1, 4);
                switch (acao)
                {
                    case 1:
                        pikachu.Comer();
                        break;
                    case 2:
                        pikachu.correr();
                        break;
                    case 3:
                        pikachu.dormir();
                        pikachu.Idade++;
                        break;
                }
                if (pikachu.Forca <= 0 || pikachu.Caloria < 0)
                {
                    pikachu.morrer();
                }
                pikachu.MostrarDetalhes();
            }
        }

        void pedidos()
        {
            var products = new List<Product>
        {
            new Product("Teclado", 100m),
            new Product("Mouse", 50m)
        };

            int discountType = 1; // 0 = nada, 1 = 10% , 2 = 20% fixo etc.
            int shippingMethod = 2; // 1 = sedex(20), 2 = normal(10), 3 = gratis

            decimal total = CalculateTotal(products, discountType, shippingMethod);
            Console.WriteLine($"Total: {total}");
        }

        void PedidosMelhorado()
        {
            var products = new List<Product>
        {
            new Product("Teclado", 100m),
            new Product("Mouse", 50m)
        };

            var discount = new DescontoComPorcentagemStrategy(0.10m); // 10%
            var shipping = new CondicionalEntregaGratisStrategy(200m);

            var order = new Pedido(products, discount, shipping);
            Console.WriteLine($"Subtotal: {order.Subtotal()}");
            Console.WriteLine($"Discount: {order.Desconto()}");
            Console.WriteLine($"Shipping: {order.Entrega()}");
            Console.WriteLine($"Total: {order.Total()}");
        }
        static decimal CalculateTotal(List<Product> products, int discountType, int shippingMethod)
        {
            decimal subtotal = products.Sum(p => p.Price);

            // desconto com switch -> toda vez que precisar de novo desconto, mexe aqui
            decimal discount = discountType switch
            {
                0 => 0m,
                1 => subtotal * 0.10m,
                2 => 20m,
                _ => 0m
            };

            // frete com regras espalhadas
            decimal shipping = shippingMethod switch
            {
                1 => 20m,
                2 => 10m,
                3 when subtotal > 200 => 0m,
                _ => 15m
            };

            // lógica combinada misturada aqui
            if (subtotal > 300 && discountType == 0)
            {
                // promoção combinada
                discount += 30m;
            }

            return subtotal - discount + shipping;
        }
    }
}
public class Rectangle { 
    public virtual int Width { get; set; } 
    public virtual int Height { get; set; } 
}
public class Square : Rectangle
{
    public override int Width { set { base.Width = base.Height = value; } }
    public override int Height { set { base.Width = base.Height = value; } }
}

public record Product(string Name, decimal Price);
