// Sample for Environment class summary
using KVSTORE;

class Program
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine
            ("Please pass in an argument");
            return;
        }
        using Store store = new Store();
        store.Run(args[0], args);
    }
}