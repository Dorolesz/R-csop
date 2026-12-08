namespace R_csop
{
    public enum BugLevel
    {
        Playable = 1, Buggy = 2, Broken = 3, Unbelievable = 4
    }
    public enum GameCategory
    {
        Action = 1, Shooter = 2, Racing = 3, Strategy = 4,
        Adventure = 5
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            FreddyDChannel f = new FreddyDChannel
            (
                "Name",
                "games.txt",
                "episodes.txt"
            );

            Console.WriteLine("Van olyan játék, amely legalább két epizódban szerepel.");

            Console.WriteLine("Összesített hibapontszám:");

            Console.WriteLine("Van olyan epizód, amelyben a disleke-ok száma meghaladja a nézettség tizedét.");

            Console.WriteLine("Legalább 10 éves Unbelievable játékok:");

            Console.WriteLine($"Playable {f.GetOldUnbelievableGames} db");

            f.VisualizeBugLevels();
        }
    }
}
