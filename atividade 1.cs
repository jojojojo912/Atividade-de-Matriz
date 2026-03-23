using System;

class Exercicio1 {
    static void Main() {
        int[] vetor = new int[15];

        for (int i = 0; i < 15; i++) {
            Console.Write($"Digite o valor para a posição {i}: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nValores nas posições pares do vetor:");
        for (int i = 0; i < 15; i += 2) {
            Console.WriteLine($"Posição {i}: {vetor[i]}");
        }
    }
}