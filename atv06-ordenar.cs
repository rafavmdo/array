/* Crie um array para 5 números (digitado pelo usuário) e ordene os números no array, 
na sequencia apresente os números ordenados, utilizar somente recursos explicados em aula. */

int[] numeros = new int[5];
int x;

for (int i = 0; i < 5; i++)
{
    Console.Write($"Digite um número inteiro {i + 1}: ");
    numeros[i] = int.Parse(Console.ReadLine()!);
}

Console.WriteLine();

for (int verificar = 0; verificar < 5; verificar++)
{
    for (int organizar = 0; organizar < 4; organizar++)
    {
        if (numeros[organizar] > numeros[organizar + 1])
        {
            x = numeros[organizar];
            numeros[organizar] = numeros[organizar + 1];
            numeros[organizar + 1] = x;
        }
    }
}

for (int listar = 0; listar < 5; listar++)
{
    Console.WriteLine(numeros[listar]);
}
 