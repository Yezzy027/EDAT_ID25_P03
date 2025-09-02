internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Numero menor\n");

        var numeros = new List<int>() { 21, 6, 27, 7, 13, 12, 14, 2, 10 };

        var numeroMenor = (List<int> arreglo) =>
        {            
            int menor = arreglo[0];
            for (int i = 1; i < arreglo.Count; i++)
            {
                if (arreglo[i] < menor)
                {
                    menor = arreglo[i];
                }
            }
            return menor;
        };

        int men = numeroMenor(numeros);

        Console.WriteLine("El numero menor es: " + men);

        Console.ReadKey();
    }
}