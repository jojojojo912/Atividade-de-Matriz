using System;

class Exercicio5 {
    static void Main() {
        string[] nomes = new string[10];
        double[,] notas = new double[10, 3];
        double[] medias = new double[10];

        for (int i = 0; i < 10; i++) {
            Console.Write($"\nNome do aluno {i + 1}: ");
            nomes[i] = Console.ReadLine();

            double somaNotas = 0;
            for (int j = 0; j < 3; j++) {
                Console.Write($"Digite a nota {j + 1}: ");
                notas[i, j] = double.Parse(Console.ReadLine());
                somaNotas += notas[i, j];
            }
            medias[i] = somaNotas / 3.0;
        }

        Console.WriteLine("\n--- Relatório de Alunos ---");
        for (int i = 0; i < 10; i++) {
            if (medias[i] >= 7.0) {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("APROVADO - ");
            } else {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("REPROVADO - ");
            }
            
            Console.WriteLine($"Nome: {nomes[i]} | Notas: {notas[i, 0]:F1}, {notas[i, 1]:F1}, {notas[i, 2]:F1} | Média: {medias[i]:F2}");
        }
        Console.ResetColor(); 
    }
}