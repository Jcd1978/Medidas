double cm, m, km;

Console.Clear();

// Pedindo para o usuário digitar a medida em metros
Console.ForegroundColor = ConsoleColor.Blue;
Console.Write("Entre com a medida (em metros): ");

// Usuário digitando...
Console.ForegroundColor = ConsoleColor.Red;
m = Convert.ToDouble(Console.ReadLine());

cm = m * 100;
km = m / 1000;

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n--- Equivalência ---");
Console.WriteLine($"{cm} cm");
Console.WriteLine($"{m} m");
Console.WriteLine($"{km} Km");

Console.ResetColor();