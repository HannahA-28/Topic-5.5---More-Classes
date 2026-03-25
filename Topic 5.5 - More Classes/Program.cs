namespace Topic_5._5___More_Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Die die1, die2;

            die1 = new Die();
            die1.Color = ConsoleColor.Green;
            die2 = new Die();


            Console.WriteLine(die1);
            die1.RollDie();
            die1.DrawRoll();
            Console.WriteLine(die1);
        }
    }
}