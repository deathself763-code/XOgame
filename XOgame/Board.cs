using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XOgame
{
    internal class Board
    {
        public char[,] Grid;
        public int Size ;

        public Board(int size=3)
        {
            Size = size;
            Grid = new char[Size, Size];
            InitializeBoard();
        }
        public void InitializeBoard()
        {
            Grid = new char[Size, Size];
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    Grid[row, col] = ' ';
                    
                }
            }
        }
        public void DisplayBoard()
        {
            
            Console.WriteLine("   1   2   3");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"{i + 1}  ");
                for (int j = 0; j < Size; j++)
                {
                    Console.Write(Grid[i, j]);
                    if (j < 2) Console.Write(" | ");
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("  ---+---+---");
            }
            
        }
        public bool IsCellEmpty(int row,int col)
        {
            return Grid[row, col] == ' ';
        }
        public void MakeMove(int row, int column, char symbol)
        {
            if (IsCellEmpty(row - 1, column - 1))
                Grid[row - 1, column - 1] = symbol;
            else
                Console.WriteLine("This cell is not empty, pls try again");

        }

        public bool CheckWin(char symbol)
        {
            for (int row = 0; row < Size; row++)
            {
                if (Grid[row,0]==symbol&& Grid[row, 1] == symbol&& Grid[row, 2] == symbol)
                {
                    return true;
                }
            }
            for (int col = 0; col < Size; col++)
            {
                if (Grid[0,col]==symbol&& Grid[1, col] == symbol && Grid[2, col] == symbol )
                {
                    return true; 
                }
            }

            if (Grid[0, 0] == symbol && Grid[1, 1] == symbol && Grid[2, 2] == symbol)
            { return true; }

            if (Grid[0, 2] == symbol && Grid[1, 1] == symbol && Grid[2, 0] == symbol)
            { return true; }


            return false;
        }
        public bool IsBoardFull()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (Grid[row,col]==' ')
                    {
                        return false;
                        
                    }

                }

            }
            return true;

        }


    }
}
