namespace DiceGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SixSidedDie sixSidedDie = new SixSidedDie();
            sixSidedDie.PlayerChoices();

            bool allSixes = false;
            while (allSixes == false)
            {                
                List<int> item = sixSidedDie.Throw();

                Console.WriteLine();
                Console.Write($"{sixSidedDie.ThrowCounter}.");
                foreach (int thrw in item)
                {
                    Console.Write($"{thrw}".PadLeft(3));
                }
                Console.WriteLine();

                if (item.Distinct().Count() == 1 && item.First() == 6)
                {
                    Console.WriteLine(sixSidedDie.ThrowCounter);
                    allSixes = true;
                }
            }
            
            
        }
    }
}
