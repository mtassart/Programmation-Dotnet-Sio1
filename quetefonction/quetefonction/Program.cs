namespace quetefonction
{
    internal class Program
    {
        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }
        static void Main()
        {
            Console.Write("Entrez un niveau : ");
            int niveau = int.Parse(Console.ReadLine());
            int xp = ExperienceRequise(niveau);
            Console.WriteLine("Pour atteindre le niveau " + niveau + ", il faut " + xp + " XP.");
        }
    }
}
// Calcule les XP nécessaires pour atteindre un niveau
   
