DateTime fecha;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese una fecha (ejemplo: 20/03/2026): ");
    correcto = DateTime.TryParse(Console.ReadLine(), out fecha);

    if (!correcto)
    {
        Console.WriteLine("Fecha inválida...");
        Console.WriteLine("Presione cualquier tecla para intentar nuevamente...");
        Console.ReadKey();
    }
    Console.ReadKey();
} while (!correcto);

Console.Clear();
Console.WriteLine("Fecha válida en formato corto: " + fecha.ToShortDateString());
Console.ReadKey();