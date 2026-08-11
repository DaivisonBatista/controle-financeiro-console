
int opcao = -1;
decimal saldo = 0;

while (opcao != 0)
{
    Console.WriteLine("\n ==CONTROLE FINANCEIRO==");
    Console.WriteLine("1 - Cadastrar receita");
    Console.WriteLine("2 - Cadastrar despesa");
    Console.WriteLine("3 - Ver saldo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    bool conseguiuConverter = int.TryParse(Console.ReadLine(), out int opcaoDigitada);
    if (!conseguiuConverter)
    {
        Console.WriteLine("Digite apenas numeros! ");
        continue;
    }
    opcao = opcaoDigitada;
    switch (opcao)
    {
        case 1:

            Console.WriteLine("Você escolheu Cadastrar receita");
            Console.Write("Digite o valor da receita: ");
            bool converteReceita = decimal.TryParse(Console.ReadLine(), out decimal receita);

            if (!converteReceita)
            {
                Console.WriteLine("Digite um valor numérico");
                continue;
            }
            if (receita <= 0)
            {
                Console.WriteLine("O valor deve ser maior que zero(0)!");
                continue;
            }

            saldo += receita;
            Console.WriteLine($"Receita de R$ {receita:F2} cadastrada");
            break;

        case 2:

            Console.WriteLine("Você escolheu cadastrar despesa");
            Console.Write("Digite o valor da despesa: ");
            bool converteDespesa = decimal.TryParse(Console.ReadLine(), out decimal despesa);

            if (!converteDespesa)
            {
                Console.WriteLine("Digite um valor numérico ");
                continue;
            }
            if (despesa <= 0)
            {
                Console.WriteLine("O valor deve ser maior que zero(0)! ");
                continue;
            }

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
            Console.WriteLine("Opção inválida, tente novamente");
            break;

    }

}