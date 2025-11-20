namespace task4;

class Program
{
    static void Main(string[] args)
    {
        Player player1 = new Player();
        Player player2 = new Player("Abishek Thapa", 23, 80);
        Console.WriteLine("Player 2:");
        Console.WriteLine("Name: " + player2.playerName);
        Console.WriteLine("Level: " + player2.level);
        Console.WriteLine("Health: " + player2.health);



        
    }
}
