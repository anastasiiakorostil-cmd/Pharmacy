
using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
bool running = true;

// Головний цикл програми
while (running)
{
    ShowMenu();
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1": ShowAbout(); break;
        case "2": ShowCostTable(); break;
        case "3": ShowReportTable(); break;
        case "0": running = false; break;
        default: Console.WriteLine("Немає такого пункту."); break;
    }

    if (running)
        Pause();
    else
        Console.WriteLine("До побачення!");
}

// Головне меню
static void ShowMenu()
{
    Console.WriteLine("=== АПТЕКА ===");
    Console.WriteLine("1 - Довідка");
    Console.WriteLine("2 - Таблиця вартості");
    Console.WriteLine("3 - Звіт за днями");
    Console.WriteLine("0 - Вихід");
    Console.Write("Ваш вибір: ");
}

// Довідка про застосунок
static void ShowAbout()
{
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
}

// Пауза та очищення екрана
static void Pause()
{
    Console.WriteLine("\nНатисніть будь-яку клавішу...");
    Console.ReadKey(true);
    Console.Clear();
}

// Обчислення вартості
static double CalculateCost(double weight, double price)
{
    return weight * price;
}

// Введення кроку табулювання
static void ShowCostTable()
{
    double step = ReadDouble("Введіть крок ваги: ", 0.01, 0.5);
    PrintCostTable(0.5, 4, step);
}

// Табулювання функції
static void PrintCostTable(double start, double end, double step)
{
    Console.WriteLine($"{"Вага, кг",12}{"Ціна, грн",15}");

    for (double x = start; x <= end + 1e-9; x += step)
    {
        double y = CalculateCost(x, 120);
        Console.WriteLine($"{x,12:F2}{y,15:F2}");
    }
}

// Введення розмірів таблиці
static void ShowReportTable()
{
    int rows = ReadInt("Кількість форм випуску: ", 1, 10);
    int cols = ReadInt("Кількість днів: ", 1, 31);

    PrintReportTable(rows, cols);
}

// Обчислення значення клітинки
static int CalculateValue(int row, int col)
{
    return row * col + 2;
}

// Побудова таблиці
static void PrintReportTable(int rows, int cols)
{
    int total = 0;

    // Заголовок таблиці
    Console.Write($"{"Форма",10}");

    for (int j = 1; j <= cols; j++)
        Console.Write($"{"День " + j,10}");

    Console.WriteLine($"{"Разом",10}");

    // Рядки та їхні підсумки
    for (int i = 1; i <= rows; i++)
    {
        int rowSum = 0;
        Console.Write($"{i,10}");

        for (int j = 1; j <= cols; j++)
        {
            int value = CalculateValue(i, j);
            Console.Write($"{value,10}");
            rowSum += value;
        }

        Console.WriteLine($"{rowSum,10}");
        total += rowSum;
    }

    // Підсумки стовпців
    Console.Write($"{"Разом",10}");

    for (int j = 1; j <= cols; j++)
    {
        int colSum = 0;

        for (int i = 1; i <= rows; i++)
            colSum += CalculateValue(i, j);

        Console.Write($"{colSum,10}");
    }

    // Загальний підсумок
    Console.WriteLine($"{total,10}");
}

// Введення дробового числа з перевіркою
static double ReadDouble(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);

        if (!double.TryParse(Console.ReadLine(), out double value))
            Console.WriteLine("Потрібно ввести число.");
        else if (double.IsNaN(value) || value < min || value > max)
            Console.WriteLine($"Введіть число від {min} до {max}.");
        else
            return value;
    }
}

// Введення цілого числа з перевіркою
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);

        if (!int.TryParse(Console.ReadLine(), out int value))
            Console.WriteLine("Потрібно ввести ціле число.");
        else if (value < min || value > max)
            Console.WriteLine($"Введіть число від {min} до {max}.");
        else
            return value;
    }
}


