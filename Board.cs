using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe2025;

public class Board
{
    public int[,] Data { get; } = new int[3, 3];



    public void PrintBoard()
    {
        // print the board
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                char symbol = Data[row, col] switch
                {
                    1 => 'X',
                    -1 => 'O',
                    _ => ' '
                };
                Console.Write($" {symbol} ");
                if (col < 2)
                    Console.Write("|");
            }
            Console.WriteLine();
            if (row < 2)
                Console.WriteLine("---+---+---");
        }
    }

    public static void PrintBoardWithNumbers()
    {
        int cellNumber = 1;
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                Console.Write($" {cellNumber} ");
                if (col < 2)
                    Console.Write("|");
                cellNumber++;
            }
            Console.WriteLine();
            if (row < 2)
                Console.WriteLine("---+---+---");
        }
    }


}



