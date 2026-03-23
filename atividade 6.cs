using System;

class Exercicio6 {
    static char[,] tabuleiro = {
        {'1', '2', '3'},
        {'4', '5', '6'},
        {'7', '8', '9'}
    };

    static void Main() {
        int jogadas = 0;
        bool fimDeJogo = false;

        while (!fimDeJogo && jogadas < 9) {
            Console.Clear();
            ImprimirTabuleiro();

            int jogadorAtual = (jogadas % 2 == 0) ? 1 : 2;
            char simbolo = (jogadorAtual == 1) ? 'X' : 'O';

            Console.Write($"\nJogador {jogadorAtual} ({simbolo}), escolha uma posição (1-9): ");
            char escolha = Console.ReadLine()[0];

            if (MarcarPosicao(escolha, simbolo)) {
                fimDeJogo = ChecarVitoria();
                if (fimDeJogo) {
                    Console.Clear();
                    ImprimirTabuleiro();
                    Console.WriteLine($"\n*** Parabéns! Jogador {jogadorAtual} venceu! ***");
                }
                jogadas++;
            } else {
                Console.WriteLine("Posição inválida ou já ocupada. Aperte ENTER para tentar novamente.");
                Console.ReadLine();
            }
        }

        if (!fimDeJogo) {
            Console.Clear();
            ImprimirTabuleiro();
            Console.WriteLine("\n*** Deu velha! Empate! ***");
        }
    }

    static void ImprimirTabuleiro() {
        Console.WriteLine("JOGO DA VELHA\n");
        Console.WriteLine($" {tabuleiro[0, 0]} | {tabuleiro[0, 1]} | {tabuleiro[0, 2]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {tabuleiro[1, 0]} | {tabuleiro[1, 1]} | {tabuleiro[1, 2]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {tabuleiro[2, 0]} | {tabuleiro[2, 1]} | {tabuleiro[2, 2]} ");
    }

    static bool MarcarPosicao(char escolha, char simbolo) {
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                if (tabuleiro[i, j] == escolha && tabuleiro[i, j] != 'X' && tabuleiro[i, j] != 'O') {
                    tabuleiro[i, j] = simbolo;
                    return true;
                }
            }
        }
        return false;
    }

    static bool ChecarVitoria() {
        
        for (int i = 0; i < 3; i++) {
            if (tabuleiro[i, 0] == tabuleiro[i, 1] && tabuleiro[i, 1] == tabuleiro[i, 2]) return true;
            if (tabuleiro[0, i] == tabuleiro[1, i] && tabuleiro[1, i] == tabuleiro[2, i]) return true;
        }
        
        if (tabuleiro[0, 0] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 2]) return true;
        if (tabuleiro[0, 2] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 0]) return true;

        return false;
    }
}