int precio;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese el precio del producto ");
    correcto = int.TryParse(Console.ReadLine(), out precio);

    if (!correcto || precio < 0)
    {
        Console.WriteLine("Edad invalida... vuelva a intentar");
        Console.WriteLine("Precione cualquier tecla, para que pueda volver a intentar");
    }
    Console.ReadKey();
} while (!correcto || precio <= 0);
Console.Clear();
Console.WriteLine($"Precio correcto: {precio}");
Console.ReadKey();