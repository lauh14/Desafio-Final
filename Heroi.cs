using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio
{
    internal class Heroi : Entidade
    {
        public TipoClasse Classe { get; private set; }
        public int Forca { get; private set; }

        public Heroi(string nome, TipoClasse classe, int pontosDeVida, int forca)
        {
            Nome = nome;
            Classe = classe;
            PontosDeVida = pontosDeVida;
            Forca = forca;
        }

        public override void Atacar(ICombate alvo)
        {
            string mensagemAtaque = "";
            switch (Classe)
            {
                case TipoClasse.Guerreiro:
                    mensagemAtaque = $"{Nome} golpeou com sua espada!";
                    break;
                case TipoClasse.Mago:
                    mensagemAtaque = $"{Nome} lançou uma bola de fogo!";
                    break;
                case TipoClasse.Arqueiro:
                    mensagemAtaque = $"{Nome} disparou uma flecha certeira!";
                    break;
            }
            Console.WriteLine(mensagemAtaque);
            alvo.ReceberDano(Forca);
        }
        public void UsarPocao()
        {
            UsarPocao(20);
        }

        public void UsarPocao(int pontosDeCura)
        {
            PontosDeVida += pontosDeCura;
            Console.WriteLine($"{Nome} usou uma poção e recuperou {pontosDeCura} de vida!");
        }
    }
}
