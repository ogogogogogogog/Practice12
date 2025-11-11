using System;
namespace Practice12
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== Задание 1: Calculator =====
            Console.WriteLine(Calculator.Add(5, 3));
            Console.WriteLine(Calculator.Subtract(5, 3));
            Console.WriteLine(Calculator.Multiply(5, 3));
            Console.WriteLine(Calculator.Divide(10, 2));
            Console.WriteLine(Calculator.Divide(10, 0));

            Console.WriteLine();

            // ===== Задание 2: ProgramConfig =====
            ProgramConfig.ShowInfo();

            Console.WriteLine();

            // ===== Задание 3: ObjectCounter =====
            var obj1 = new ObjectCounter();
            var obj2 = new ObjectCounter();
            var obj3 = new ObjectCounter();
            ObjectCounter.ShowCount();

            Console.WriteLine();

            // ===== Задание 4: Book =====
            var book = new Book("123-456", "Война и мир", "Толстой");
            book.ShowInfo();

            Console.WriteLine();

            // ===== Задание 5: Settings =====
            Settings.ShowPath();

            Console.ReadLine();
        }
    }
}