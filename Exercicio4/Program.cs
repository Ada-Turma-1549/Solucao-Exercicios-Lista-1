namespace Exercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Quantos anos você tem?");
            var idade = Console.ReadLine();
            var idadeInteiro = Convert.ToInt32(idade);

            var novaIdade = idadeInteiro + 1;
            var mensagem = "No próximo ano, você terá " + novaIdade + " anos!";
            Console.WriteLine(mensagem);
        }
    }
}
