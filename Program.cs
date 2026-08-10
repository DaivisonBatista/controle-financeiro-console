using System.Threading.Tasks.Dataflow;

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n ==CONTROLE FINANCEIRO==");
    Console.WriteLine("1 - Cadastrar receita");
    Console.WriteLine("2 - Cadastrar despesa");
    Console.WriteLine("3 - Ver saldo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha um opção");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
        Console.WriteLine("Você escolheu Cadastrar receita");
        break;
        case 2: 
        Console.WriteLine("Você escolheu Cadastrar despesa");
        break;
        case 3:
        Console.WriteLine("Você escolheu ver saldo");
        break;
        case 0:
        Console.WriteLine("Encerrando...");
        break;
        default:
        Console.WriteLine("Opção invalida, tente novamente");
        break;

    }

}