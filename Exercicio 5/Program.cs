namespace Exercicio_5
{
	internal class Program
	{
		static void Main(string[] args)
		{
			string[] nomes = new string[10];
			double[,] notas = new double[10, 3];
			double[] medias = new double[10];

			for (int i = 0; i < 10; i++)
			{
				Console.Write($"\nDigite o nome do {i + 1}º aluno: ");
				nomes[i] = Console.ReadLine();

				double soma = 0;

				for (int j = 0; j < 3; j++)
				{
					Console.Write($"Digite a {j + 1}ª nota: ");
					notas[i, j] = double.Parse(Console.ReadLine());
					soma += notas[i, j];
				}

				medias[i] = soma / 3;
			}

			Console.WriteLine("\n===== RELATÓRIO DOS ALUNOS =====");

			for (int i = 0; i < 10; i++)
			{
				if (medias[i] >= 7.0)
				{
					Console.ForegroundColor = ConsoleColor.Blue;
				}
				else
				{
					Console.ForegroundColor = ConsoleColor.Red;
				}

				Console.WriteLine($"\nAluno: {nomes[i]}");

				Console.Write("Notas: ");
				for (int j = 0; j < 3; j++)
				{
					Console.Write(notas[i, j] + " ");
				}

				Console.WriteLine($"\nMédia: {medias[i]:F2}");

				if (medias[i] >= 7.0)
				{
					Console.WriteLine("Situação: APROVADO");
				}
				else
				{
					Console.WriteLine("Situação: REPROVADO");
				}

				Console.ResetColor();
			}
		}
	}
}
