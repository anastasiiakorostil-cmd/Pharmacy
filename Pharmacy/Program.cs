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
            Console.WriteLine("Поки не зроблено.");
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
