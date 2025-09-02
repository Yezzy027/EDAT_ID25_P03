using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Numero Mayor\n");

        Func<int, int, int, int> numeroMayor = (a, b, c) =>
        {
            int max = a;
            if (b > max) max = b;
            if (c > max) max = c;
            return max;
        };

        int resultado = numeroMayor(100, 25, 70);

        Console.WriteLine("El número mayor es: " + resultado);

        Console.ReadKey();
    }
}