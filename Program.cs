using C3POHelp.Game_Domain;

internal class Program
{
    private static void Main(string[] args)
    {
        HealthSystem healthSystem = new HealthSystem(100);
        healthSystem.TakeDamage(10);
        healthSystem.TakeDamage(10);
        healthSystem.Heal(5);

        string message;

        if (healthSystem.IsAlive)
        {
            message = "im not dead yet!";
        }
        else message = "Player is destroyed";

        Console.WriteLine($"{healthSystem.CurrentHealth} HP -> {message}");
    }
}
