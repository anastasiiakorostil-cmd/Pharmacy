using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Місткість сховища
const int Capacity = 100;

// Паралельні масиви
int[] ids = new int[Capacity];
string[] names = new string[Capacity];
string[] manufacturers = new string[Capacity];
int[] formIds = new int[Capacity];
int[] quantities = new int[Capacity];
double[] prices = new double[Capacity];
int[] expiryDays = new int[Capacity];
bool[] prescriptions = new bool[Capacity];

// Лічильники
int count = 0;
int nextId = 1;

bool running = true;

// Головний цикл
while (running)
{
    ShowMenu();
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            PrintMedicines(ids, names, manufacturers, formIds,
                quantities, prices, expiryDays, prescriptions,
                count);
            break;

        case "2":
            AddMedicine(ids, names, manufacturers, formIds,
                quantities, prices, expiryDays, prescriptions,
                ref count, ref nextId);
            break;

        case "3":
            FillDemoData(ids, names, manufacturers, formIds,
                quantities, prices, expiryDays, prescriptions,
                ref count, ref nextId);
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
    Console.WriteLine("1 - Показати всі записи");
    Console.WriteLine("2 - Додати лікарський засіб");
    Console.WriteLine("3 - Заповнити готовими записами");
    Console.WriteLine("0 - Вихід");
    Console.Write("Ваш вибір: ");
}

// Додавання лікарського засобу
static void AddMedicine(int[] ids, string[] names,
    string[] manufacturers, int[] formIds,
    int[] quantities, double[] prices,
    int[] expiryDays, bool[] prescriptions,
    ref int count, ref int nextId)
{
    // Перевірка місткості
    if (count >= ids.Length)
    {
        Console.WriteLine("Сховище заповнене!");
        return;
    }

    // Введення полів
    string name = ReadText("Назва: ");
    string manufacturer = ReadText("Виробник: ");
    int formId = ReadInt("Код форми випуску: ", 1, int.MaxValue);
    int quantity = ReadInt("Кількість: ", 0, int.MaxValue);
    double price = ReadDouble("Ціна: ", 0.01, 100000);
    int expiry = ReadInt("Термін придатності (днів): ", 0, int.MaxValue);
    bool prescription = ReadBool("За рецептом (так/ні): ");

    // Заповнення масивів
    ids[count] = nextId;
    names[count] = name;
    manufacturers[count] = manufacturer;
    formIds[count] = formId;
    quantities[count] = quantity;
    prices[count] = price;
    expiryDays[count] = expiry;
    prescriptions[count] = prescription;

    // Збільшення лічильників
    count++;
    nextId++;

    Console.WriteLine($"Додано лікарський засіб №{ids[count - 1]}.");
    Console.WriteLine($"Кількість записів: {count}");
}

// Перевірка тексту
static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string value = (Console.ReadLine() ?? "").Trim();

        if (value.Length > 0)
            return value;

        Console.WriteLine("Поле не може бути порожнім!");
    }
}

// Перевірка цілого числа
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out int value)
            && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введіть ціле число від {min} до {max}.");
    }
}

// Перевірка дробового числа
static double ReadDouble(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);

        if (double.TryParse(Console.ReadLine(), out double value)
            && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введіть число від {min} до {max}.");
    }
}

// Перевірка логічного значення
static bool ReadBool(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string value = (Console.ReadLine() ?? "").Trim().ToLower();

        if (value == "так")
            return true;

        if (value == "ні")
            return false;

        Console.WriteLine("Введіть так або ні.");
    }
}

// Пауза та очищення екрана
static void Pause()
{
    Console.WriteLine("\nНатисніть будь-яку клавішу...");
    Console.ReadKey(true);
    Console.Clear();
}

// Виведення лікарських засобів таблицею
static void PrintMedicines(int[] ids, string[] names,
    string[] manufacturers, int[] formIds,
    int[] quantities, double[] prices,
    int[] expiryDays, bool[] prescriptions, int count)
{
    // Перевірка порожнього сховища
    if (count == 0)
    {
        Console.WriteLine("Записів поки немає.");
        return;
    }

    // Заголовок таблиці
    Console.WriteLine(
        $"{"Код",5} {"Назва",-20} {"Виробник",-20} " +
        $"{"Форма",7} {"К-сть",7} {"Ціна",10} " +
        $"{"Днів",7} {"Рецепт",8}");

    Console.WriteLine(new string('-', 91));

    // Виведення записів
    for (int i = 0; i < count; i++)
    {
        string mark = prescriptions[i] ? "так" : "ні";

        Console.WriteLine(
            $"{ids[i],5} {names[i],-20} {manufacturers[i],-20} " +
            $"{formIds[i],7} {quantities[i],7} {prices[i],10:F2} " +
            $"{expiryDays[i],7} {mark,8}");
    }

    Console.WriteLine($"\nКількість записів: {count}");

    // Виведення підсумкової величини
    int expiring = CountExpiring(expiryDays, count);

    Console.WriteLine($"Записів із терміном до 30 днів: {expiring}");
}

// Підрахунок засобів із терміном до 30 днів
static int CountExpiring(int[] expiryDays, int count)
{
    int result = 0;

    for (int i = 0; i < count; i++)
    {
        if (expiryDays[i] >= 0 && expiryDays[i] <= 30)
        {
            result++;
        }
    }

    return result;
}

// Заповнення готовими записами
static void FillDemoData(int[] ids, string[] names,
    string[] manufacturers, int[] formIds,
    int[] quantities, double[] prices,
    int[] expiryDays, bool[] prescriptions,
    ref int count, ref int nextId)
{
    // Перевірка вільного місця
    if (ids.Length - count < 6)
    {
        Console.WriteLine("Недостатньо місця для шести записів!");
        return;
    }

    // Готові демонстраційні дані
    string[] demoNames =
    {
        "Засіб А", "Засіб Б", "Засіб В",
        "Засіб Г", "Засіб Д", "Засіб Е"
    };

    string[] demoManufacturers =
    {
        "Виробник А", "Виробник Б", "Виробник В",
        "Виробник А", "Виробник Б", "Виробник В"
    };

    int[] demoForms = { 1, 2, 3, 1, 2, 3 };
    int[] demoQuantities = { 20, 15, 30, 10, 25, 40 };
    double[] demoPrices = { 85, 120, 65, 150, 95, 110 };
    int[] demoExpiry = { 25, 90, 15, 180, 30, 60 };
    bool[] demoPrescriptions =
    {
        false, true, false, true, false, false
    };

    // Додавання готових записів
    for (int i = 0; i < 6; i++)
    {
        ids[count] = nextId;
        names[count] = demoNames[i];
        manufacturers[count] = demoManufacturers[i];
        formIds[count] = demoForms[i];
        quantities[count] = demoQuantities[i];
        prices[count] = demoPrices[i];
        expiryDays[count] = demoExpiry[i];
        prescriptions[count] = demoPrescriptions[i];

        count++;
        nextId++;
    }

    Console.WriteLine("Додано 6 готових записів.");
    Console.WriteLine($"Кількість записів: {count}");
}
