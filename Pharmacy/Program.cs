using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
bool running = true;

while (running)
{
    Console.WriteLine("=== АПТЕКА ===");
    Console.WriteLine("1 - Довідка");
    Console.WriteLine("2 - Таблиця вартості");
    Console.WriteLine("3 - Звіт за днями");
    Console.WriteLine("0 - Вихід");
    Console.Write("Ваш вибір: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("Тема: Аптека");
            Console.WriteLine("Сутність: Лікарський засіб");
            Console.WriteLine("int - код");
            Console.WriteLine("string - назва");
            Console.WriteLine("string - виробник");
            Console.WriteLine("int - код форми випуску");
            Console.WriteLine("int - кількість");
            Console.WriteLine("double - ціна");
            Console.WriteLine("int - термін придатності");
            Console.WriteLine("bool - чи за рецептом");
            break;

        case "2":
            // Табулювання функції вартості
            double price = 120;

            Console.Write("Введіть крок ваги: ");

            if (!double.TryParse(Console.ReadLine(),
                out double step) || step < 0.01 ||
                step > 0.5 || double.IsNaN(step))
            {
                Console.WriteLine("Некоректний крок!");
                break;
            }

            Console.WriteLine($"{"Вага, кг",12}{"Ціна, грн",15}");

            for (double x = 0.5; x <= 4 + 1e-9; x += step)
            {
                double y = x * price;
                Console.WriteLine($"{x,12:F2}{y,15:F2}");
            }
            break;

        case "3":
            Console.WriteLine("Поки не зроблено.");
            break;

        case "0":
            running = false;
            Console.WriteLine("До побачення!");
            break;

        default:
            Console.WriteLine("Немає такого пункту.");
            break;
    }

    if (running)
    {
        Console.WriteLine("\nНатисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
}
