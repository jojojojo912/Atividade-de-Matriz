using System;

class Exercicio4 {
    static void Main() {
        int[,] matriz = new int[5, 5];
        int contador = 1;

        
        for (int i = 0; i < 5; i++) {
            for (int j = 0; j < 5; j++) {
                matriz[i, j] = contador++;
            }
        }

        Console.WriteLine("--- Diagonais da Matriz 5x5 ---");
        for (int i = 0; i < 5; i++) {
            for (int j = 0; j < 5; j++) {
               
                if (i == j || i + j == 4) {
                    Console.Write(matriz[i, j].ToString("D2") + " ");
                } else {
                    Console.Write("   "); 
                }
            }
            Console.WriteLine();
        }
    }
}