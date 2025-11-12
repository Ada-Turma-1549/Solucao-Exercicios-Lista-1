namespace Exercicio2
{
    // Nomes de Classes, Métodos e Propriedades -> Pascal Case
    // Nomes de Variáveis Locais -> camel Case
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Qual é o nome da sua cidade natal?");
            var cidade = Console.ReadLine();

            Console.WriteLine("Qual é a sua comida favorita?");
            var comidaFavorita = Console.ReadLine();

            Console.Write("Que legal! Eu adoraria visitar ");
            Console.Write(cidade);
            Console.Write(" e experimentar ");
            Console.Write(comidaFavorita);
            Console.Write("!");
        }
    }
}
