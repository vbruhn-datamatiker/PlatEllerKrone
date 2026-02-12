namespace PlatEllerKrone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vælg Plat eller Krone");
            string choice = Console.ReadLine().ToLower();

            Random random = new Random();
            int coinResult = random.Next(0, 2);
            int userChoice;

            if (choice == "plat")
            {
                userChoice = 0;
            } else if (choice == "krone")
            {
                userChoice = 1;
            } else
            {
                Console.WriteLine("Ugyldigt valg");
                return;
            }

            if (userChoice == coinResult)
            {
                Console.WriteLine("Du har vundet! ");
            } else
            {
                Console.WriteLine("Du har tabt!");
            }
        }
    }
}
