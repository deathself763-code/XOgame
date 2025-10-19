using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XOgame
{
    public class PLayer
    {
        public string Name { get; set; }
        public char Symbol { get; set; }
        public PLayer(string name,char symbol )
        {
            Name = name;
            Symbol = symbol;
        }
        Board abdo = new Board(3);

        public Tuple<int,int> GetMove()
        {
            int row, col;

            bool currentmove = true;
            do
            {
                Console.WriteLine("pls enter the row");
                 row = int.Parse(Console.ReadLine());
                Console.WriteLine("pls enter the col");
                 col = int.Parse(Console.ReadLine());


                if (row != 0 && row != 1 && row != 2)
                {
                    if (col != 0 && col != 1 && col != 2)
                    {
                        Console.WriteLine("pls enter a number between 0,1,2 ");
                        currentmove = false;

                    }
                }
            }
            while (!currentmove);
           

                
            return Tuple.Create(row, col);
            
          


        }

    }
}
