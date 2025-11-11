double a, b, c, delta, x1, x2;

Console.Write("Digite o valor de [a]...: ");
a = Convert.ToDouble(Console.ReadLine()!);

Console.Write("Digite o valor de [b]...: ");
b = Convert.ToDouble(Console.ReadLine()!);

Console.Write("Digite o valor de [c]...: ");
c = Convert.ToDouble(Console.ReadLine()!);

Console.WriteLine($"Equação informada é ({a})x + ({b}) + ({c})");

if (a == 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("Isso não é uma equação de segundo grau, porque [a] é igual 0");
}
else
{
    delta = Math.Pow(b, 2) - 4 * a * c;
    Console.WriteLine($"delta igual a {delta:N2}");

    if (delta < 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.Write($"Não possui raíz real, pois a raíz é {delta}");
    }
    else
    {
        x1 = (-b + Math.Sqrt(delta)) / (2 * a);

        if (delta == 0)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($" x igual a {x1:N2}");
        }
            else{
                x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" x' igual a {x1:N2}");
                Console.WriteLine($" x'' igual a {x2:N2}");
                }

    }


}

Console.ResetColor();
