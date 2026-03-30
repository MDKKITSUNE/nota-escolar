string nota1 = Console.ReadLine();
int nota2 = Convert.ToInt32(nota1);

if (nota2 < 5)
{
	Console.WriteLine("voce esta reprovado");
}
else if (nota2 >= 5 && nota2 <= 7)
{
	Console.WriteLine("Voce esta de Recuperacao");
}


else
{
	Console.WriteLine("voce foi aprovado");
}