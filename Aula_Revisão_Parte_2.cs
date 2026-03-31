   using System.Runtime.InteropServices;
internal class Program
    {

      double numero01;
      double numero02;
      double resultado;

    public void progam(){
        this.numero01 = 0;
        this.numero02 = 0;
        this.resultado = 0;

    }
    private static void Main(string[] args)
    {
        Program calculadora = new Program();

        Console.Clear();

        string opcao;

    Console.WriteLine("CALCULADORA");
    Console.WriteLine("1-SOMA");
    Console.WriteLine("2-Subtrair");
    Console.WriteLine("3-Multiplicar");
    Console.WriteLine("4-Dividir");
    Console.WriteLine("5-SAIR");

    
    opcao = Console.ReadLine();

        if (opcao == "1")
        {
            calculadora.somar();
        }
        if (opcao == "2")
        {
            calculadora.subtrair();
        }
        if (opcao == "3")
        {
            calculadora.multiplicar();
        }
        if (opcao == "4")
        {
            calculadora.dividir();
        }
        if (opcao == "5")
        {
            Console.WriteLine("SAINDO...");
        }
    }

    public void coletar()
    {
        Console.Clear();
        Console.WriteLine("Digite o primeiro numero");
        numero01 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Digite o segundo numero");
        numero02 = Convert.ToDouble(Console.ReadLine());
    }

    public void somar()
    {
        Program coletar = new Program();
        coletar.coletar();
        resultado = numero01 + numero02;
        Console.WriteLine("resultado");
    }
    public void subtrair()
    {
        Program coletar = new Program();
        coletar.coletar();
        resultado = numero01 - numero02;
        Console.WriteLine("resultado");
    }
     public void multiplicar()
    {
        Program coletar = new Program();
        coletar.coletar();
        resultado = numero01 * numero02;
        Console.WriteLine("resultado");
    }
    public void dividir()
    {
        Program coletar = new Program();
        coletar.coletar();
        resultado = numero01 / numero02;
        Console.WriteLine("resultado");
    }
}