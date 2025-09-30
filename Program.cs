using System.Threading;

namespace Desafio
{
    public class Jogo
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bem-vindo ao Mini Jogo de Aventura!");
            Console.WriteLine("-----------------------------------");

            Console.Write("Digite o nome do seu herói: ");
            string nomeHeroi = Console.ReadLine();

            Console.WriteLine("\nEscolha a classe do seu herói:");
            Console.WriteLine("1. Guerreiro (Mais vida)");
            Console.WriteLine("2. Mago (Mais ataque)");
            Console.WriteLine("3. Arqueiro (Equilibrado)");
            Console.Write("Sua escolha: ");
            int escolhaClasse = int.Parse(Console.ReadLine());

            Heroi heroi;
            switch (escolhaClasse)
            {
                case 1:
                    heroi = new Heroi(nomeHeroi, TipoClasse.Guerreiro, 120, 15);
                    break;
                case 2:
                    heroi = new Heroi(nomeHeroi, TipoClasse.Mago, 80, 25);
                    break;
                case 3:
                    heroi = new Heroi(nomeHeroi, TipoClasse.Arqueiro, 100, 20);
                    break;
                default:
                    Console.WriteLine("Opção inválida. Escolhendo Guerreiro por padrão.");
                    heroi = new Heroi(nomeHeroi, TipoClasse.Guerreiro, 120, 15);
                    break;
            }
            Console.WriteLine($"\nVocê criou o herói {heroi.Nome}, um {heroi.Classe}!");

            Monstro monstro = new Monstro("Orc", 80, 10);
            Console.WriteLine($"\nUm feroz {monstro.Nome} aparece! Prepare-se para a batalha!");
            Thread.Sleep(1500);

            while (heroi.PontosDeVida > 0 && monstro.PontosDeVida > 0)
            {
                Console.WriteLine("\n--- Status ---");
                Console.WriteLine($"{heroi.Nome}: {heroi.PontosDeVida} de vida");
                Console.WriteLine($"{monstro.Nome}: {monstro.PontosDeVida} de vida");

                Console.WriteLine("\nO que você vai fazer?");
                Console.WriteLine("1. Atacar");
                Console.WriteLine("2. Usar Poção");
                Console.Write("Sua escolha: ");
                int escolhaAcao = int.Parse(Console.ReadLine());
                Console.WriteLine("-----------------------------------");
                Thread.Sleep(500);

                switch (escolhaAcao)
                {
                    case 1:
                        heroi.Atacar(monstro);
                        break;
                    case 2:
                        heroi.UsarPocao();
                        break;
                    default:
                        Console.WriteLine("Ação inválida. Você perdeu o turno!");
                        break;
                }

                if (monstro.PontosDeVida > 0)
                {
                    Thread.Sleep(1000);
                    monstro.Atacar(heroi);
                }
            }

            Console.WriteLine("\n-----------------------------------");
            if (heroi.PontosDeVida <= 0)
            {
                Console.WriteLine("Você foi derrotado! Fim de jogo.");
            }
            else
            {
                Console.WriteLine($"Parabéns! Você derrotou o {monstro.Nome}!");
            }
            Console.WriteLine("-----------------------------------");
        }
    }
}
