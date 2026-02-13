using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random ran = new Random();

            Card[] pack = new Card[36];

            string[] lear = new string[] { "6", "7", "8", "9", "10", "валет", "дама", "король", "туз" };

            string[] type = new string[] { "черви", "пики", "буби", "крести" };

            int count = 0;
            foreach (var i in lear)
            {
                foreach (var j in type)
                {
                    pack[count] = new Card(i, j);
                    count++;
                }
            }

            Card card;
            int ind;
            for (int ii = 0; ii < 10; ii++)
            {
                for (int i = 1; i < pack.Length; i++)
                {
                    ind = ran.Next(i, pack.Length-1);
                    card = pack[i - 1];
                    pack[i - 1] = pack[ind];
                    pack[ind] = card;
                }
            }

            foreach (var i in pack)
                Console.WriteLine(i.get_info);
            {
            }

            Console.WriteLine();

            Console.ReadKey();
        }
    }
    class Card
    {
        string lear;
        string type;
        public Card(string type, string lear)
        {
            this.lear = lear;
            this.type = type;
        }

        public string get_info
        {
            get
            {
                return type + ' ' + lear;
            }
        }
    }
}
