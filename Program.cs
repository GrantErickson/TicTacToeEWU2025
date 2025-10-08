// See https://aka.ms/new-console-template for more information
using System.Numerics;
using TicTacToe2025;

Board board = new();

Board.PrintBoardWithNumbers();

bool isRunning = true;
int player = -1;
do
{
    player *= -1;
    board.PrintBoard();
    var b = new Board();
    Console.Write($"Player {(player == 1 ? "X" : "O")} Move (1-9): ");
    var input = Console.ReadLine();
    int totalMoves = 0;
    // Convert 1-9 into an array position
    if (int.TryParse(input, out int intInput) && intInput >= 1 && intInput <= 9)
    {
        totalMoves++;
        int row = (intInput - 1) / 3;
        int col = (intInput - 1) % 3;

        board.Data[row, col] = player;

        // See if a player has won
        // Check rows and columns
        for (int i = 0; i < 3; i++)
        {
            if (Math.Abs(board.Data[i, 0] + board.Data[i, 1] + board.Data[i, 2]) == 3 ||
                Math.Abs(board.Data[0, i] + board.Data[1, i] + board.Data[2, i]) == 3)
            {
                isRunning= false;
                break;
            }
        }
        // Check diagonals
        if (Math.Abs(board.Data[0, 0] + board.Data[1, 1] + board.Data[2, 2]) == 3 ||
            Math.Abs(board.Data[0, 2] + board.Data[1, 1] + board.Data[2, 0]) == 3)
        {
            isRunning = false;
        }

        if (totalMoves == 9)
        {
            player = 0;
            isRunning = false;
        }

    }


} while (isRunning);


board.PrintBoard();

// Declare the winner

if (player == 0)
{
    Console.WriteLine("It's a draw!");
}
else
{
    Console.WriteLine($"Player {(player == 1 ? "X" : "O")} wins!");
}


// Print a board with 1-9 for each cell
