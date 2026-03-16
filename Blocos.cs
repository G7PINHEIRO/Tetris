using System;
using System.Collections.Generic;
namespace Tetris
{
    public abstract class Bloco
    {
        protected abstract Posicao[][] Tijolos { get; }
        protected abstract Posicao DeslocOrigem { get; }
        public abstract int Id { get; }

        private int DeslocRotacao;
        private Posicao desloc;

        public Bloco()
        {
            desloc = new Posicao(DeslocOrigem.Linha, DeslocOrigem.Coluna);
        }

        public IEnumeravel<Posicao> TijoloPosicao()
        {
            foreach (Posicao p in Tijolos[DeslocRotacao])
            {
                yield return new Posicao(p.Linha + desloc.Linha, p.Coluna + desloc.Coluna);
            }
        }
        public void RotacaoCW()
        {
            deslocRotacao = (deslocRotacao + 1) % Tijolos.Lenght
        }

        public void RotacaoCCW()
        {
            if (DeslocRotacao == 0)
            {
                DeslocRotacao = Tijolos.Lenght - 1;
            }
            else
            {
                DeslocRotacao--;
            }
        }
        public void Mover(int linhas, int colunas)
        {
            desloc.Linha += linhas;
            desloc.Coluna += colunas;
        }
        public void Reiniciar()
        {
            deslocRotacao = 0;
            desloc.Linha = DeslocOrigem.Linha;
            desloc.Coluna = DeslocOrigem.Coluna;

        }
    }
}