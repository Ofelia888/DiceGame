using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceGame
{
    public abstract class Die
    {
        public int Amount { get; set; }
        public int Sides { get; set; }

        public Random Random { get; set; }
        public int ThrowCounter { get; set; }
        public Die()
        {
            Random = new Random();
            ThrowCounter = 0;
        }

        public void PlayerChoices()
        {

            Console.WriteLine("Choose type of die... (4, 6, 20)");
            try
            {
                string input = Console.ReadLine();
                Sides = int.Parse(input);
            }
            catch (Exception)
            {
                PlayerChoices();
            }

            Console.WriteLine("Choose amount of die...");
            try
            {
                string input = Console.ReadLine();
                Amount = int.Parse(input);
            }
            catch (Exception)
            {
                PlayerChoices();
            }

            //Console.WriteLine($"Press 'X' to throw {Amount} {Sides}-sided die...");
            //string triggerThrow = Console.ReadLine();
            //if (triggerThrow != "X" || triggerThrow != "x")
            //{
            //    PlayerChoices();
            //}
        }
        public abstract List<int> Throw();
    }

    public class SixSidedDie : Die
    {
        public SixSidedDie() { }
        
        public override List<int> Throw()
        {
            List<int> throws = new List<int>();
            ThrowCounter++;

            for (int i = 0; i < Amount; i++)
            {
                throws.Add(Random.Next(1, Sides + 1));
            }

            return throws;
        }
    }
}
