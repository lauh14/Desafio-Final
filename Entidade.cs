using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio
{
    public abstract class Entidade : ICombate
    {
        public string Nome { get; protected set; }
        public int PontosDeVida { get; protected set; }
        public abstract void Atacar(ICombate alvo);

        public virtual void ReceberDano(int dano)
        {
            PontosDeVida -= dano;
            if (PontosDeVida < 0)
            {
                PontosDeVida = 0;
            }
            Console.WriteLine($"{Nome} recebeu {dano} de dano!");
        }
    }
}
