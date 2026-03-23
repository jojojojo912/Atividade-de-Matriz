using System;

class Exercicio3 {
    static void Main() {
        int[,] matriz = new int[3, 5];

        Console.WriteLine("Preenchendo a Matriz 3x5");
        for (int i = 0; i < 3; i++) {
            int somaLinha = 0;
            for (int j = 0; j < 5; j++) {
                Console.Write($"Digite o valor da posição [{i},{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
                somaLinha += matriz[i, j]; 
            }
            Console.WriteLine($"-> A soma dos valores da linha {i} é: {somaLinha}\n");
        }
    }
}