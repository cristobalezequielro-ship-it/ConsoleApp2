// See https://aka.ms/new-console-template for more information
Console.WriteLine("dame un numero primo y un numero par separados por espacio");
string[] entrada = Console.ReadLine().Split(' ');
if (entrada.Length == 2 && int.TryParse(entrada[0], out int numero) && int.TryParse(entrada[1], out int numero2))
{
    bool esPrimo = true;
    for (int i = 2; i <= Math.Sqrt(numero); i++)
    {
        if (numero % i == 0)
        {
            esPrimo = false;
            break;
        }
    }
    if (esPrimo && numero2 % 2 == 0)
    {
        Console.WriteLine("El numero es primo y el segundo es par");
        int suma = numero + numero2;
        Console.WriteLine($"La suma de los dos números es: {suma}");
    }
    else
    {
        Console.WriteLine("El numero no es primo o el segundo no es par");
    }
}
else
{
    Console.WriteLine("Entrada inválida. Debes ingresar dos números separados por espacio.");
}
