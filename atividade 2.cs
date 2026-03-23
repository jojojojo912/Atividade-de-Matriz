using System;

class Exercicio2 {
    static void Main() {
        string[] nomes = new string[10];
        double[] precos = new double[10];

        Console.WriteLine("Cadastro de Produtos");
        for (int i = 0; i < 10; i++) {
            Console.Write($"Nome do produto {i + 1}: ");
            nomes[i] = Console.ReadLine();
            Console.Write($"Preço do produto {i + 1}: R$ ");
            precos[i] = double.Parse(Console.ReadLine());
        }

        Console.Write("\nDigite o valor máximo para a pesquisa: R$ ");
        double valorBusca = double.Parse(Console.ReadLine());

        Console.WriteLine("\nProdutos Encontrados");
        for (int i = 0; i < 10; i++) {
            if (precos[i] <= valorBusca) {
                Console.WriteLine($"Produto: {nomes[i]} - Preço: R$ {precos[i]:F2}");
            }
        }
    }
}