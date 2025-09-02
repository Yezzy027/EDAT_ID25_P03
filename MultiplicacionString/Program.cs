internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Multiplicacion de String y Entero\n");

        Func<string, int, string> multiplicacion = (texto, numero) => 
        {
            string resultado = "";
            for (int i = 0; i < numero; i++)
            {
                resultado += texto;
            }
            return resultado;
        };
        string resultado = multiplicacion("Hola ", 5);
        Console.WriteLine("El texto multiplicado es: " + resultado);

        Console.ReadKey();
    }
}