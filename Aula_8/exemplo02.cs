double N1, N2, N3, media;

Console.WriteLine("Digite suas notas separadas pela tecla enter: ");
N1=double.Parse(Console.ReadLine());
N2=double.Parse(Console.ReadLine());
N3=double.Parse(Console.ReadLine());

media=(N1+N2+N3)/3;

Console.WriteLine($"Sua nota é {media}.");
