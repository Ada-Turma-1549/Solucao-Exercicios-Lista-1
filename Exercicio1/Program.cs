namespace Exercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Escrever textos na tela
            // Console.Write("Olá Mundo!")
            // Console.WriteLine("Olá Mundo de Novo!")
            Console.WriteLine("Qual é o seu nome?");
            var nome = Console.ReadLine();

            //Olá, Pietro! Seja bem-vindo!
            Console.Write("Olá, ");
            Console.Write(nome);
            Console.Write("! Seja bem-vindo!");
        }
    }
}
