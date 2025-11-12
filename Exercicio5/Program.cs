namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Digite o nome do produto: Caneta
            Console.Write("Digite o nome do produto: ");
            var produto = Console.ReadLine();
            Console.Write("Digite a quantidade em estoque: ");
            var quantidade = Console.ReadLine();
            Console.WriteLine();

            var mensagem = "Produto \"" + produto + "\" cadastrado com " + quantidade + " unidades em estoque.";
            Console.WriteLine(mensagem);
        }
    }
}
