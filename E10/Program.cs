int cantidad;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese la cantidad de productos a comprar: ");
    correcto = int.TryParse(Console.ReadLine(), out cantidad);

    if (!correcto || cantidad <= 0)
    {
        Console.WriteLine("Cantidad inválida...");
        Console.WriteLine("Presione cualquier tecla para intentar nuevamente...");
    }
    Console.ReadKey();
} while (!correcto || cantidad <= 0);

Console.Clear();
Console.WriteLine($"La cantidad de productos ingresados: {cantidad}");
Console.ReadKey();