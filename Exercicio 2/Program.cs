namespace Exercicio_2
{
	internal class Program
	{
		static void Main(string[] args)
		{
			string[] nomes = new string[10];
			double[] precos = new double[10];

			for (int i = 0; i < 10; i++)
			{
				Console.Write($"Digite o nome do {i + 1}º produto: ");
				nomes[i] = Console.ReadLine();

				Console.Write($"Digite o preço do {i + 1}º produto: ");
				precos[i] = double.Parse(Console.ReadLine());
			}

			Console.Write("\nDigite um valor para filtrar os produtos: ");
			double valor = double.Parse(Console.ReadLine());

			Console.WriteLine("\nProdutos com preço até " + valor + ":");

			for (int i = 0; i < 10; i++)
			{
				if (precos[i] <= valor)
				{
					Console.WriteLine($"Produto: {nomes[i]} | Preço: {precos[i]}");
				}
			}
		}
	}
}
