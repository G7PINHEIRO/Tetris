using System;
namespace {
    public class TBloco : Bloco
    {
        private readonly Posicao[][] tijolos = new Posicao[][]
        {
        new Posicao[] { new(0,1), new(1,0), new(1,1), new(1,2) },
        new Posicao[] { new(0,1), new(1,1), new(1,2), new(2,1) },
        new Posicao[] { new(1,0), new(1,1), new(1,2), new(2,1) },
        new Posicao[] { new(0,1), new(1,0), new(1,1), new(2,1) },
        };
        public override int Id => 6;
        protected override Posicao DeslocOrigem => new Posicao(0, 3);
        protected override Posicao[][] Tijolos => tijolos;
    }
}