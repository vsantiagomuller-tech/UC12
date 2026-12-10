using System.Numerics; // Importa o tipo Complex.
 
double a, b, c, delta; // Cria variáveis reais.
Complex raizDelta, x1, x2; // Cria variáveis complexas.
 
Console.WriteLine("Digite as constantes a, b e c, " + // Pede os valores.
 "separadas pela tecla ENTER: "); // Continua a mensagem.
a = double.Parse(Console.ReadLine()); // Lê e converte 'a'.
 
if (a == 0) // Testa se 'a' é zero.
{ // Abre o bloco do 'if'.
 Console.WriteLine("Uma equacao quadratica " + // Avisa que não é quadrática.
 "necessita que o valor de a " + // Explica a regra.
 "seja diferente de 0"); // Fecha o aviso.
 return; // Encerra o programa.
} // Fecha o bloco do 'if'.
 
b = double.Parse(Console.ReadLine()); // Lê e converte 'b'.
c = double.Parse(Console.ReadLine()); // Lê e converte 'c'.
 
delta = (b * b) - 4 * a * c; // Calcula o delta.
 
// Uma conta so, para qualquer delta // Avisa que serve para todo delta.
raizDelta = Complex.Sqrt(delta); // Tira raiz, até negativa.
x1 = (-b + raizDelta) / (2 * a); // Calcula a primeira raiz.
x2 = (-b - raizDelta) / (2 * a); // Calcula a segunda raiz.
 
if (delta >= 0) // Vê se há raízes reais.
{ // Abre o bloco real.
 Console.WriteLine($"As raizes para {a}, {b} e {c} " + // Mostra início do texto.
 $"sao {x1.Real} e {x2.Real}."); // Mostra as partes reais.
} // Fecha o bloco real.
else // Entra se delta for negativo.
{ // Abre o bloco complexo.
 Console.WriteLine("Voce tem duas raizes complexas"); // Avisa raízes complexas.
 
 Console.WriteLine($"As raizes para {a}, {b} e {c} sao:"); // Mostra cabeçalho das raízes.
 Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i"); // Imprime x1 no formato a + bi.
 Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i"); // Imprime x2 ajustando o sinal.
} // Fecha o bloco complexo.
 