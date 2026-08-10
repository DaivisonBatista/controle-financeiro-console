

int opcao = -1;
double saldo = 0;

while (opcao != 0)
{
    Console.WriteLine("\n ==CONTROLE FINANCEIRO==");
    Console.WriteLine("1 - Cadastrar receita");
    Console.WriteLine("2 - Cadastrar despesa");
    Console.WriteLine("3 - Ver saldo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha um opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
        Console.WriteLine("Você escolheu Cadastrar receita");
        Console.Write("Digite o Valor da receita: ");
        double receita = double.Parse(Console.ReadLine());
        saldo += receita;
        Console.WriteLine($"Receita de R$ {receita:F2} cadastrada");
        break;

        case 2: 
        Console.WriteLine("Você escolheu Cadastrar despesa");
        Console.Write("Digite o valor da despesa: ");
        double despesa = double.Parse(Console.ReadLine());
        saldo -= despesa;
        Console.WriteLine($"Despesa de R$ {despesa:F2} cadastrada");
        break;

        case 3:
        Console.WriteLine("Você escolheu ver saldo");
        Console.WriteLine($"Saldo atual R$ {saldo:F2}");
        break;
        case 0:
        Console.WriteLine("Encerrando...");
        break;
        default:
        Console.WriteLine("Opção invalida, tente novamente");
        break;

    }

}