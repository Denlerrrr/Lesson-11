namespace Lesson_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите два значения");
            double b = Convert.ToDouble(Console.ReadLine());
            double k = Convert.ToDouble(Console.ReadLine());

            Uravnenie uravnenie = new Uravnenie(b, k);
            Console.WriteLine(uravnenie.Root());
            Console.ReadKey();
        }
    }
}
