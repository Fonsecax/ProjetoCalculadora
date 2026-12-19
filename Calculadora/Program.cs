using Calc = Calculadora.Services.Calculadora;

var calc = new Calc(DateTime.Now.ToString("yyyy-MM-dd"));

if (args.Length == 3 && int.TryParse(args[0], out var left) && int.TryParse(args[2], out var right))
{
    try
    {
        Console.WriteLine(Execute(args[1], left, right));
    }
    catch (Exception ex) when (ex is ArgumentException or DivideByZeroException)
    {
        Console.WriteLine(ex.Message);
        Environment.ExitCode = 1;
    }

    return;
}

Console.WriteLine("Calculadora — digite: <numero> <operador> <numero> (ex.: 2 + 3). Digite 'sair' para encerrar.");

while (true)
{
    Console.Write("> ");
    var line = Console.ReadLine();

    if (line is null || line.Trim().Equals("sair", StringComparison.OrdinalIgnoreCase))
        break;

    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3 || !int.TryParse(parts[0], out left) || !int.TryParse(parts[2], out right))
    {
        Console.WriteLine("Entrada inválida. Use o formato: 2 + 3");
        continue;
    }

    try
    {
        Console.WriteLine(Execute(parts[1], left, right));
    }
    catch (Exception ex) when (ex is ArgumentException or DivideByZeroException)
    {
        Console.WriteLine(ex.Message);
    }
}

int Execute(string op, int a, int b) => op switch
{
    "+" => calc.Somar(a, b),
    "-" => calc.Subtrair(a, b),
    "*" => calc.Multiplicar(a, b),
    "/" => calc.Dividir(a, b),
    _ => throw new ArgumentException($"Operador inválido: {op}. Use +, -, * ou /.")
};
