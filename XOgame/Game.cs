using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace XOgame
{
    internal class Game
    {
        public Board board;
        private PLayer player1;
        private PLayer player2;
        private PLayer currentPlayer;
        private bool gameOver;
        private PLayer winner;

        public Game()
        {
              board = new Board(3);
            board.InitializeBoard();
            Console.WriteLine("enter player1 name: ");
            string name1 = Console.ReadLine();
            Console.WriteLine("pls enter player2 name: ");
            string name2 = Console.ReadLine();
            player1 =new PLayer(name1, 'x');
            player2 = new PLayer(name2, 'o');
            currentPlayer = player1;

        }
        public void StartGame()
        {
            while (!gameOver)
            {
                PlayTurn();
                CheckGameStatus();
                if (gameOver) break;
                else SwitchPlayer();
            }
            board.DisplayBoard();
            Console.WriteLine();
            DisplayResult();

        }
        public void PlayTurn()
        {
           
            board.DisplayBoard();
            Tuple<int, int> Move = currentPlayer.GetMove();
            board.MakeMove(Move.Item1, Move.Item2, currentPlayer.Symbol);
        }
        public void CheckGameStatus()
        {
            if (board.CheckWin(currentPlayer.Symbol))
            {
                winner = currentPlayer;
                gameOver = true;
                
            }
            else if (board.IsBoardFull())
            {
                winner = null;
                gameOver = true;
            }
        }
        public void DisplayResult()
        {
            if (winner == null)
            {
                Console.WriteLine("The game ended in a draw!");
            }
            else
            {
                Console.WriteLine($"The winner is {winner.Name}!");
            }
        }
        public void SwitchPlayer()
        {
            if (currentPlayer == player1) currentPlayer = player2;
            else currentPlayer = player1;
        }

    }
}
