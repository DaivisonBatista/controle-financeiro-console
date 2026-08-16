
int opcao = -1;
decimal saldo = 0;

while (opcao != 0)
{
    ExibirMenu();

    opcao = LerOpcao();




    switch (opcao)
    {
        case 1:
            saldo = CadastrarReceita(saldo);
            break;

        case 2:
            saldo = CadastrarDespesa(saldo);
            break;

        case 3:

            MostrarSaldo(saldo);
            break;

        case 0:
            Console.WriteLine("Encerrando...");
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente");
            break;

    }

}

void ExibirMenu()
{
    Console.WriteLine("\n ==CONTROLE FINANCEIRO==");
    Console.WriteLine("1 - Cadastrar receita");
    Console.WriteLine("2 - Cadastrar despesa");
    Console.WriteLine("3 - Ver saldo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
}

int LerOpcao()
{
    bool conseguiuConverter = int.TryParse(Console.ReadLine(), out int opcaoDigitada);
    while (!conseguiuConverter)
    {
        Console.WriteLine("Digite apenas numeros! ");
        conseguiuConverter = int.TryParse(Console.ReadLine(), out opcaoDigitada);
    }
    return opcaoDigitada;

}

decimal CadastrarReceita(decimal saldoReceita)
{
    Console.WriteLine("Você escolheu Cadastrar receita");
    decimal receita = LerValorValido("Digite o valor da receita: ");
    Console.WriteLine($"Receita de R$ {receita:F2} cadastrada");
    return saldoReceita + receita;

}

decimal CadastrarDespesa(decimal saldoDespesa)
{
    Console.WriteLine("Você escolheu cadastrar despesa");
    decimal despesa = LerValorValido("Digite o valor da despesa: ");
    Console.WriteLine($"Despesa de R$ {despesa:F2} cadastrada");
    return saldoDespesa - despesa;
}

void MostrarSaldo(decimal saldoTotal)
{
    Console.WriteLine("Você escolheu ver saldo");
    Console.WriteLine($"Saldo atual R$ {saldoTotal:F2}");
}

decimal LerValorValido(string mensagem)
{
    Console.Write(mensagem);
    bool converterValor = decimal.TryParse(Console.ReadLine(), out decimal valor);

    while (!converterValor || valor <= 0)
    {
        Console.WriteLine("Digite um valor maior que zero(0)!");
        converterValor = decimal.TryParse(Console.ReadLine(), out valor);
    }

    return valor;

}