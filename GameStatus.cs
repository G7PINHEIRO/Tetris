using System;
namespace Tetris
{
	public class GameStatus
	{
		private Bloco blocoAtual;
		public Bloco BlocoAtual
		{
			get => blocoAtual;
			private set
			{
				blocoAtual = value;
				blocoAtual.Reiniciar();
			}
		}
		public GameGrade GameGrade { get; }
		public FilaBloco FilaBloco { get; }
		public bool FimDeJogo { get; private set; }

		public GameStatus()
		{
			GameGrade = new GameGrade(22, 10);
			FilaBloco = new FilaBloco();
			BlocoAtual = FilaBloco.LerAtualize();

			private bool BlocoEncaixa()
			{
				foreach (Posicao p in BlocoAtual.TijoloPosicao())
				{
					if (!GameGrade.EstaVazio(p.Linha , p.Coluna))
					{
						return false;
					}
				}
				return true;
			}

			public void BlocoRotacaoCW()
			{
				BlocoAtual.RotacaoCW();
				if (!BlocoEncaixa())
				{
					BlocoAtual.RotacaoCCW();
				}
			}
			public void RotacaoCCW()
			{
				BlocoAtual.RotacaoCCW();
				if (!BlocoEncaixa())
				{
					BlocoAtual.RotacaoCW();
				}
			}
		}

		public void MovaBlocoEsq()
		{
			BlocoAtual.Mova(0, -1);
			if (!BlocoEncaixa())
			{
				BlocoAtual.Mova(0,1);
			}
		}

		public void MovaBlocoDir()
		{
			BlocoAtual.MovaDir(0, 1);
			if (!BlocoEncaixa())
			{
				BlocoAtual.Mova(0, -1);
			}
		}

		private bool JogoAcabou()
		{
			return (!GameGrade.LinhaEstaVazia(0) && GameGrade.LinhaEstaVazia(1));
		}
		private void ColocaBloco()
		{
			foreach (Posicao p in BlocoAtual.TijoloPosicao())
			{
				GameGrade[p.Linha, p.Coluna] = BlocoAtual.Id;
			}

			GameGrade.LimparLinhaCheia();

			if (JogoAcabou())
			{
				FimDeJogo = true;
			}
			else
			{
				BlocoAtual = FilaBloco.LerAtualize();
			}

        }
		public void MovaBlocoBaixo()
		{
			BlocoAtual.Mova(1, 0);
			if (!BlocoEncaixa())
			{
				BlocoAtual.Mova(-1, 0);
				ColocaBloco();
			}
		}
	}
}
