double numero;
double raiz;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese un número: ");
    correcto = double.TryParse(Console.ReadLine(), out numero);

    if (!correcto || numero < 0)
    {
        Console.WriteLine("Valor inválido...");
        Console.WriteLine("Presione cualquier tecla para intentar nuevamente...");
    }
    Console.ReadKey();
} while (!correcto || numero < 0);

raiz = Math.Sqrt(numero);

Console.Clear();
Console.WriteLine($"La raíz cuadrada de {numero} es: {raiz}");
Console.ReadKey();