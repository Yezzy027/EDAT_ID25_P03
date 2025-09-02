internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Calculadora de Promedio\n");

        var numeros = new List<int>() { 21, 6, 27, 7, 13, 12, 14, 2, 10 };

        var promedio = (List<int> arreglo) =>
        {
            double prom = arreglo[0];
            int cont = 1;
            for (int i = 1; i < arreglo.Count; i++)
            {
                cont=cont+1;

                prom = prom+arreglo[i];
            }
            prom = prom / cont;
            return prom;
        };

        double result = promedio(numeros);

        Console.WriteLine("El promedio es: ......................................................................" + result);

        Console.ReadKey();
    }
}