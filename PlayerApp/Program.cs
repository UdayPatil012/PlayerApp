namespace PlayerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player p1 = new Player(1, "Jack", 34);
            Player p2 = new Player(2, "Raj", 45);

            Console.WriteLine($"Id: {p1.GetId()}, Name: {p1.GetName()}, Age: {p1.GetAge()}");
            Console.WriteLine($"Id:{p2.GetId()}, Name: {p2.GetName()}, Age: {p2.GetAge()}");

            Player elder = p1.WhoIsElder(p2);
            Console.WriteLine($"Elder Player: {elder.GetName()}");

        }
    }
}
