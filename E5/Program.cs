int numero;
string claseNumero;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese el numero de estudaintes del curso: ");
    correcto = int.TryParse(Console.ReadLine(), out numero);
    if (!correcto || numero <= 0)
    {
        Console.WriteLine("Numero invalido");
        Console.WriteLine("Peciones cualquier tecla, para volver intentar");
    }
    Console.ReadKey();
} while (!correcto || numero<= 0);

if (numero % 2 == 0)
{
    claseNumero = "Par";
}
else
{
    claseNumero = "Impar";
}

Console.Clear();
Console.WriteLine($"Su numero es: {numero} y es {claseNumero}");
Console.ReadKey();