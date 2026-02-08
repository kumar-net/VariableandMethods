namespace VariableandMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Variable v = new Variable();
            int m = v.mul(10, 20);
            Console.WriteLine(m);
            Console.ReadLine();
        }
    }
}
