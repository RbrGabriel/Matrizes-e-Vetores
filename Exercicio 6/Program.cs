namespace Exercicio_6
{
	internal class Program
	{
		static void Main(string[] args)
		{
			char[,] tabuleiro = new char[3, 3];
			int jogadas = 0;
			bool venceu = false;

			for (int i = 0; i < 3; i++)
				for (int j = 0; j < 3; j++)
					tabuleiro[i, j] = ' ';

			while (jogadas < 9 && !venceu)
			{
				Console.Clear();
				ExibirTabuleiro(tabuleiro);

				char jogador = (jogadas % 2 == 0) ? 'X' : 'O';
				Console.WriteLine($"\nJogador {jogador}, faça sua jogada:");

				Console.Write("Linha (0 a 2): ");
				int linha = int.Parse(Console.ReadLine());

				Console.Write("Coluna (0 a 2): ");
				int coluna = int.Parse(Console.ReadLine());

				if (tabuleiro[linha, coluna] != ' ')
				{
					Console.WriteLine("Posição já ocupada! Pressione uma tecla...");
					Console.ReadKey();
					continue;
				}

				tabuleiro[linha, coluna] = jogador;
				jogadas++;

				if (VerificarVitoria(tabuleiro, jogador))
				{
					Console.Clear();
					ExibirTabuleiro(tabuleiro);
					Console.WriteLine($"\nJogador {jogador} venceu!");
					venceu = true;
				}
			}

			if (!venceu)
			{
				Console.Clear();
				ExibirTabuleiro(tabuleiro);
				Console.WriteLine("\nEmpate!");
			}
		}

		static void ExibirTabuleiro(char[,] t)
		{
			Console.WriteLine("  0   1   2");
			for (int i = 0; i < 3; i++)
			{
				Console.Write(i + " ");
				for (int j = 0; j < 3; j++)
				{
					Console.Write(t[i, j]);
					if (j < 2) Console.Write(" | ");
				}
				Console.WriteLine();
				if (i < 2) Console.WriteLine(" ---+---+---");
			}
		}

		static bool VerificarVitoria(char[,] t, char jogador)
		{
			for (int i = 0; i < 3; i++)
			{
				if (t[i, 0] == jogador && t[i, 1] == jogador && t[i, 2] == jogador)
					return true;

				if (t[0, i] == jogador && t[1, i] == jogador && t[2, i] == jogador)
					return true;
			}

			if (t[0, 0] == jogador && t[1, 1] == jogador && t[2, 2] == jogador)
				return true;

			if (t[0, 2] == jogador && t[1, 1] == jogador && t[2, 0] == jogador)
				return true;

			return false;
		}
	}
}
