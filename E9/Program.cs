double nota;
bool correcto;
string resultado;
do
{
    Console.Clear();
    Console.Write("Ingrese la nota del estudiante (0 - 100): ");
    correcto = double.TryParse(Console.ReadLine(), out nota);

    if (!correcto || nota < 0 || nota > 100)
    {
        Console.WriteLine("Nota inválida...");
        Console.WriteLine("Presione cualquier tecla para intentar nuevamente...");
    }
    Console.ReadKey();
} while (!correcto || nota < 0 || nota > 100);

if (nota >= 61)
{
    resultado = "Aprobado";
}
else
{
    resultado = "Reprobado";
}
Console.Clear();
Console.WriteLine($"La nota del estudiante {nota} y su resultaddo es: {resultado}");
Console.ReadKey();