using System;

class Program
{
    
    static long Factorial(int n)
    {
        long resultado = 1;
        for (int i = 1; i <= n; i++)
        {
            resultado *= i;
        }
        return resultado;
    }

    static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("=== CALCULADORA ===");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.WriteLine("5. Factorial");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el primer número: ");
                    double num1Suma = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese el segundo número: ");
                    double num2Suma = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {num1Suma + num2Suma}");
                    break;

                case 2:
                    Console.Write("Ingrese el primer número: ");
                    double num1Resta = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese el segundo número: ");
                    double num2Resta = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {num1Resta - num2Resta}");
                    break;

                case 3:
                    Console.Write("Ingrese el primer número: ");
                    double num1Multi = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese el segundo número: ");
                    double num2Multi = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado: {num1Multi * num2Multi}");
                    break;

                case 4:
                    Console.Write("Ingrese el dividendo: ");
                    double num1Div = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese el divisor: ");
                    double num2Div = double.Parse(Console.ReadLine());
                    if (num2Div != 0)
                        Console.WriteLine($"Resultado: {num1Div / num2Div}");
                    else
                        Console.WriteLine("Error: No se puede dividir entre cero.");
                    break;

                case 5:
                    Console.Write("Ingrese un número entero para el factorial: ");
                    int numFact = int.Parse(Console.ReadLine());
                    if (numFact >= 0)
                        Console.WriteLine($"Factorial de {numFact} = {Factorial(numFact)}");
                    else
                        Console.WriteLine("Error: El factorial no está definido para números negativos.");
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0);
    }
}
