namespace task4;

class Player
{
    public string playerName;
    public int level;
    public int health;


    public Player()
    {
        Console.WriteLine("Default constructor has been called.");
    }
    public Player(string PlayerName, int Level, int Health)
    {
        playerName = PlayerName;
        level = Level;
        health = Health;
    }
    
}