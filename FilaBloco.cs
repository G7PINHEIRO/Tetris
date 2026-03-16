using System;
namespace {
    public class FilaBloco
    {
        private readonly Bloco[] blocos = new Bloco[]
        {
            new IBloco[],
            new JBloco[],
            new LBloco[],
            new OBloco[],
            new SBloco[],
            new TBloco[],
            new ZBloco[]
        };

        private readonly Aleatorio aleatorio = new Aleatorio();
        public Bloco ProxBloco { get; private set; }

        public FilaBloco()
        {
            ProxBloco = BlocoAleatorio();
        }

        private Bloco BlocoAleatorio()
        {
            return blocos[aleatorio.Next(blocos.length)];
        }

        public Bloco LerAtualize()
        {
            Bloco bloco = ProxBloco;
            do
            {
                ProxBloco = BlocoAleatorio();
            } while (bloco.Id == ProxBloco.Id);
            return bloco;
        }
    }
}