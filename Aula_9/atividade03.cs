double a, b;
string op;
 
Console.Write("Primeiro numero: ");
a = double.Parse(Console.ReadLine());
Console.Write("Operacao (+ - * /): ");
op = Console.ReadLine();
Console.Write("Segundo numero: ");
b = double.Parse(Console.ReadLine());
 
switch (op)
{
    case "+":
        Console.WriteLine($"Resultado: {a + b}");
        break;
    case "-":
        Console.WriteLine($"Resultado: {a - b}");
        break;
    case "*":
        Console.WriteLine($"Resultado: {a * b}");
        break;
    case "/":
        if (b == 0)
        {
            Console.WriteLine("Nao existe divisao por zero");
        }
        else
        {
            Console.WriteLine($"Resultado: {a / b}");

        }
        break;
    default:
        Console.WriteLine("Operacao invalida");
        break;
}
 