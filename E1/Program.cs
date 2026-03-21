int edad;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese la edad: ");
    correcto = int.TryParse(Console.ReadLine(), out edad);

    if (!correcto)
    {
        Console.WriteLine("Edad invalida... vuelva a intentar");
        Console.WriteLine("Precione cualquier tecla, para que pueda volver a intentar");
    }
    Console.ReadKey();
} while (!correcto);
Console.Clear();
Console.WriteLine("Edad valida");
Console.ReadKey();