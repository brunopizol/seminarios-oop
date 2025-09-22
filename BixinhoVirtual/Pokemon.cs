using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrientacaoAObjetos.BixinhoVirtual
{
    public class Pokemon
    {
        public string Nome { get; set; }
        public string Classe { get; set; }
        public int Idade { get; set; }
        public bool Estado { get; set; }
        public int Caloria { get; set; }
        public int Forca { get; set; }

        public void AlterarNome(string nome)
        {
            Nome = nome;
        }

        public void AlterarClasse(string classe)
        {
            Classe = classe;
        }
        public void Nascer()
        {
            Idade = 0;
            Estado = true;
            Caloria = 10;
            Forca = 10;
            Console.WriteLine($"{Nome} nasceu!");
        }

        public void morrer()
        {
            Forca = 0;
            Estado = false;
            Console.WriteLine($"{Nome} morreu!");
        }
        public void Comer()
        {
            if(Estado && Caloria < 100)
            {
                Caloria += 10;
                Forca -= 2;
                Console.WriteLine($"{Nome} comeu e agora tem {Caloria} calorias e {Forca} de Forca.");
                return;
            }

            Console.WriteLine($"{Nome} está morto e não pode comer.");
            return;
            
            
        }
        public void correr()
        {
            if(Estado && Forca > 0)
            {
                Forca -= 5;
                Caloria -= 5;
                Console.WriteLine($"{Nome} correu e agora tem {Forca} de força e {Caloria} calorias.");
                return;
            }
        }

        public void MostrarDetalhes()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Classe: {Classe}");
            Console.WriteLine($"Idade: {Idade}");
            Console.WriteLine($"Estado: {(Estado ? "Vivo" : "Morto")}");
            Console.WriteLine($"Caloria: {Caloria}");
            Console.WriteLine($"Força: {Forca}");
        }
        public void dormir()
        {
            if(Estado)
            {
                Forca += 10;
                Caloria -= 2;
                Console.WriteLine($"{Nome} dormiu e agora tem {Forca} de força e {Caloria} calorias.");
                return;
            }
            Console.WriteLine($"{Nome} está morto e não pode dormir.");
            return;
        }
    }
}
