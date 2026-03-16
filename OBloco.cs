using System;
namespace Tetris
{
	public class OBloco : Bloco
	{
		private readonly Posicao[][] tijolos = new Posicao[][]
		{
			new Posicao[] {new (0,0), new (0,1), new (1,0), new (1,1)}
		};
		public override int Id => 4;
		protected override Position DeslocOrigem => new Posicao(0, 4);
		protected override Posicao[][] Tijolos => tijolos;
	}
}