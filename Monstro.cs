using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio
{
    internal class Monstro : Entidade
    {
        public int DanoBase { get; private set; }

        public Monstro(string nome, int pontosDeVida, int danoBase)
        {
            Nome = nome;
            PontosDeVida = pontosDeVida;
            DanoBase = danoBase;
        }

        public override void Atacar(ICombate alvo)
        {
            Console.WriteLine($"{Nome} atacou o herói!");
            alvo.ReceberDano(DanoBase);
        }
    }
}
