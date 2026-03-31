int opcao, numero01, numero02, resultado;
do
{
    Console.Clear();
    Console.WriteLine("Selecione uma opcão");
    Console.WriteLine("1-Soma");
    Console.WriteLine("2-Subtraçâo");
    Console.WriteLine("3-Divisâo");
    Console.WriteLine("4-Multiplicaçâo");
    Console.WriteLine("5-Encerrar");
    opcao = Convert.ToInt16(Console.ReadLine());

    if (opcao == 1)
    {

        Console.Clear();
        Console.WriteLine("Soma");
        Console.Write("Insira o primeiro número");
        numero01 = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Insira o segundo número");
        numero02 = Convert.ToInt16(Console.ReadLine());
        resultado = numero01 + numero02;
        Console.WriteLine("");
        Console.WriteLine("O resultado da some é:" + resultado);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu");
        Console.ReadKey();
    }
    else if (opcao == 2)
    {

        Console.Clear();
        Console.WriteLine("Subtraçâo");
        Console.Write("Insira o primeiro número");
        numero01 = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Insira o segundo número");
        numero02 = Convert.ToInt16(Console.ReadLine());
        resultado = numero01 - numero02;
        Console.WriteLine("");
        Console.WriteLine("O resultado da subtração é:" + resultado);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu");
        Console.ReadKey();
    }
    else if (opcao == 3)
    {

        Console.Clear();
        Console.WriteLine("Divisão");
        Console.Write("Insira o primeiro número");
        numero01 = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Insira o segundo número");
        numero02 = Convert.ToInt16(Console.ReadLine());
        resultado = numero01 / numero02;
        Console.WriteLine("");
        Console.WriteLine("O resultado da divisão é:" + resultado);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu");
        Console.ReadKey();
    }

    else if (opcao == 4)
    {

        Console.Clear();
        Console.WriteLine("Multiplicação");
        Console.Write("Insira o primeiro número");
        numero01 = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Insira o segundo número");
        numero02 = Convert.ToInt16(Console.ReadLine());
        resultado = numero01 * numero02;
        Console.WriteLine("");
        Console.WriteLine("O resultado da multiplicação é:" + resultado);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu");
        Console.ReadKey();
    }
    else if (opcao == 5)
    {

        Console.Clear();

    }
} while (opcao != 5);