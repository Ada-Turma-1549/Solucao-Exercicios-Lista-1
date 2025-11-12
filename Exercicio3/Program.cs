namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o primeiro número:");
            var numero1 = Console.ReadLine();

            Console.WriteLine("Digite o segundo número:");
            var numero2 = Console.ReadLine();

            var numero1Inteiro = Convert.ToInt32(numero1);
            var numero2Inteiro = Convert.ToInt32(numero2);
            var soma = numero1Inteiro + numero2Inteiro;

            var mensagem = "A soma de " + numero1 +
                " e " + numero2 + " é " + soma + ".";

            Console.Write(mensagem);
        }
    }
}
