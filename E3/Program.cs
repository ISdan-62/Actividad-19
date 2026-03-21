int numeroEstudiantes;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese el numero de estudaintes del curso: ");
    correcto = int.TryParse(Console.ReadLine(), out numeroEstudiantes);
    if (!correcto || numeroEstudiantes <= 0)
    {
        Console.WriteLine("Numero invalido");
        Console.WriteLine("Peciones cualquier tecla, para volver intentar");
    }
    Console.ReadKey();
} while (!correcto || numeroEstudiantes <= 0);
Console.Clear();
Console.WriteLine($"Numero de estudiantes: {numeroEstudiantes}");
Console.ReadKey();