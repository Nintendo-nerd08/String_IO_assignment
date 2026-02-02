Console.WriteLine("Hello, World!");
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== StringsIO Micro Adventure ===\n");

       

        Console.Write("Loading");
        Console.WriteLine("...");
        Console.WriteLine();

      

        Console.Write("Enter your hero name: ");
        string rawName = Console.ReadLine();
        

        string cleanedName = (rawName ?? "Player").Trim();
        if (cleanedName == "") cleanedName = "Player";
        string shoutName = cleanedName.ToUpper();

        Console.WriteLine($"Welcome, {cleanedName}!");
        Console.WriteLine($"BATTLE CRY: {shoutName}!");

        int score = 7;
        
        string msgConcat = "Robo score: " + score;

        // Example result: "Robo score: 7"
        string msgInterp = $"Robo score: {score}";

     
        Console.WriteLine(msgConcat);
        Console.WriteLine(msgInterp);

        Console.WriteLine("The tavern sign reads:\n\t\"NO BUGS ALLOWED\"\n");


        Console.WriteLine(@"C:\Games\Unity\Projects\CAP");
        

        Console.Write("\nEnter your level (whole number): ");
        string levelText = Console.ReadLine();

        

        bool ok = int.TryParse(levelText, out int level);
        

        if (ok)
        {
            Console.WriteLine($"Level accepted: {level}");

            Console.WriteLine($"STATUS\tName: {cleanedName}\tLevel: {level}\tScore: {score}");
        }
        else
        {
            Console.WriteLine("Invalid number. Try again.");
        }

        Console.WriteLine("\n=== End ===");
    }
}