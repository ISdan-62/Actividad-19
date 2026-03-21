int precio;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese el salario de un empleado: ");
    correcto = int.TryParse(Console.ReadLine(), out precio);

    if (!correcto || precio < 0)
    {
        Console.WriteLine("Salario invalido... vuelva a intentar");
        Console.WriteLine("Precione cualquier tecla, para que pueda volver a intentar");
    }
    Console.ReadKey();
} while (!correcto || precio < 0);
Console.Clear();
Console.WriteLine($"El salario del emleado es de: {precio}");
Console.ReadKey(); 