using App.Classes;

internal class Program
{
    static void Main()
    {
        Queue<Hero> turnOrder = new Queue<Hero>();
        Stack<string> actionHistory = new Stack<string>();

        List<Hero> heroes = new List<Hero>() { new Hero("Aria", HeroClass.Mage), new Hero("Gale", HeroClass.Rogue), new Hero("Karlach", HeroClass.Warrior) };

        foreach (Hero hero in heroes)
        {
            turnOrder.Enqueue(hero);
        }

        for (int i = 0; i < 10; i++)
        {
            Hero hero = turnOrder.Dequeue();
            string action = $"{hero.Name} the {hero.Class} attacks for {hero.CalculateDamage()} damage";
            actionHistory.Push(action);
            Console.WriteLine(action);
            turnOrder.Enqueue(hero);

            Console.WriteLine("Press ENTER to continue, or type 'undo' to undo last action:");
            string input = Console.ReadLine();
            if (input == "undo")
            {
                Console.WriteLine($"Undoing: {actionHistory.Pop()}"); Console.WriteLine();
            }
        }

        Console.WriteLine("Battle Complete!");
    }
}