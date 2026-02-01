internal class Program
{
    public static void sum(int x,int y)
    {
        Console.WriteLine($"{x}+{y}={y+x}");
        
    }
    private static void Main(string[] args)
    {
        sum(4, 5);
    }
}