int anioNacimiento;
bool correcto;
int anioActual = DateTime.Now.Year;
do
{
    Console.Clear();
    Console.Write("Ingrese su año de nacimiento: ");
    correcto = int.TryParse(Console.ReadLine(), out anioNacimiento);
    if (!correcto || anioNacimiento < 1900 || anioNacimiento > anioActual)
    {
        Console.WriteLine("Dato invalido");
        Console.WriteLine("Peciones cualquier tecla, para volver intentar");
    }
    Console.ReadKey();
} while (!correcto || anioNacimiento < 1900 || anioNacimiento > anioActual);
Console.Clear();
Console.WriteLine($"Su año de nacimiento es: {anioNacimiento}");
Console.ReadKey();