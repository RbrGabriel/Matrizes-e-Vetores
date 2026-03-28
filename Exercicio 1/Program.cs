namespace Exercicio_1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			int[] vetor = new int[15];

			for (int i = 0; i < 15; i++)
			{
				Console.Write($"Digite o {i + 1}º número: ");
				vetor[i] = int.Parse(Console.ReadLine());
			}

			Console.WriteLine("\nNúmeros nas posições pares:");
			for (int i = 0; i < 15; i++)
			{
				if (i % 2 == 0)
				{
					Console.Write(vetor[i] + " ");
				}
			}
		}
	}
}
