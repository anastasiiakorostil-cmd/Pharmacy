using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

bool running = true;

// Масив цін та лічильник
double[] prices = new double[100];
int count = 0;

// Головний цикл
while (running)
{
    ShowMenu();
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowAbout();
            break;

        case "2":
            double step = ReadDouble("Введіть крок ваги: ", 0.01, 0.5);
            PrintCostTable(0.5, 4, step);
            break;

        case "3":
            int rows = ReadInt("Кількість форм випуску: ", 1, 10);
            int cols = ReadInt("Кількість днів: ", 1, 31);
            PrintReportTable(rows, cols);
            break;

        case "4":
            if (count < prices.Length)
            {
                double price = ReadDouble("Введіть ціну: ", 0.01, 100000);
                AddValue(prices, ref count, price);
                Console.WriteLine("Ціну додано!");
                Console.WriteLine($"Кількість цін: {count}");
            }
            else
            {
                Console.WriteLine("Масив заповнений!");
            }
            break;

        case "5":
            PrintValues(prices, count);
            break;

        case "6":
            FindMax(prices, count, out double max, out int number);

            if (count == 0)
            {
                Console.WriteLine("Масив порожній!");
            }
            else
            {
                Console.WriteLine($"Кількість цін: {count}");
                Console.WriteLine($"Найбільша ціна: {max:F2} грн");
                Console.WriteLine($"Номер: {number}");
            }
            break;

        case "7":
            ShowExperiment();
            break;

        case "8":
            if (count == 0)
            {
                Console.WriteLine("Масив порожній!");
            }
            else
            {
                PrintValues(prices, count);

                int index = ReadInt("Введіть номер для видалення: ",
                    int.MinValue, int.MaxValue);

                RemoveAt(prices, ref count, index);
                Console.WriteLine($"Кількість цін: {count}");
            }
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Немає такого пункту.");
            break;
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
    Console.WriteLine("4 - Додати ціну");
    Console.WriteLine("5 - Показати ціни");
    Console.WriteLine("6 - Показати статистику");
    Console.WriteLine("7 - Дослід із параметрами");
    Console.WriteLine("8 - Видалити за номером");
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

// Обчислення значення клітинки
static int CalculateValue(int row, int col)
{
    return row * col + 2;
}

// Побудова таблиці
static void PrintReportTable(int rows, int cols)
{
    int total = 0;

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

// Перевірка дробового числа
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

// Перевірка цілого числа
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

// Додавання ціни до масиву
static void AddValue(double[] values, ref int count, double newValue)
{
    if (count >= values.Length)
    {
        Console.WriteLine("Масив заповнений!");
        return;
    }

    values[count] = newValue;
    count++;
}

// Виведення цін таблицею
static void PrintValues(double[] values, int count)
{
    if (count == 0)
    {
        Console.WriteLine("Масив порожній!");
        return;
    }

    Console.WriteLine($"{"Номер",10}{"Ціна, грн",15}");

    for (int i = 0; i < count; i++)
    {
        Console.WriteLine($"{i + 1,10}{values[i],15:F2}");
    }
}

// Пошук найбільшої ціни та її номера
static void FindMax(double[] values, int count,
    out double max, out int number)
{
    max = 0;
    number = 0;

    if (count == 0)
        return;

    max = values[0];
    number = 1;

    for (int i = 1; i < count; i++)
    {
        if (values[i] > max)
        {
            max = values[i];
            number = i + 1;
        }
    }
}

// Зміна копії числа
static void ChangeNumber(int value)
{
    value += 100;
}

// Зміна елемента масиву
static void ChangeArray(double[] values)
{
    values[0] += 100;
}

// Дослід із передаванням параметрів
static void ShowExperiment()
{
    int number = 50;
    double[] values = { 50, 70, 90 };

    Console.WriteLine($"Число до виклику: {number}");
    ChangeNumber(number);
    Console.WriteLine($"Число після виклику: {number}");

    Console.WriteLine($"Елемент масиву до виклику: {values[0]}");
    ChangeArray(values);
    Console.WriteLine($"Елемент масиву після виклику: {values[0]}");
}

// Видалення ціни за номером
static void RemoveAt(double[] values, ref int count, int index)
{
    // Перевірка номера
    if (index < 1 || index > count)
    {
        Console.WriteLine("Некоректний номер!");
        return;
    }

    // Зсування елементів вліво
    for (int i = index - 1; i < count - 1; i++)
    {
        values[i] = values[i + 1];
    }

    // Очищення останнього елемента
    values[count - 1] = 0;

    // Зменшення лічильника
    count--;

    Console.WriteLine("Ціну видалено!");
}
