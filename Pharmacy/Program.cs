using System;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
const int Capacity = 100;
int[] ids = new int[Capacity];
string[] names = new string[Capacity];
string[] manufacturers = new string[Capacity];
int[] formIds = new int[Capacity];
int[] quantities = new int[Capacity];
double[] prices = new double[Capacity];
int[] expiryDays = new int[Capacity];
bool[] prescriptions = new bool[Capacity];
int count = 0, nextId = 1;
bool running = true;
while (running)
{
    Console.WriteLine("=== АПТЕКА ===");
    Console.WriteLine("1 - Показати всі записи");
    Console.WriteLine("2 - Додати запис");
    Console.WriteLine("3 - Пошук");
    Console.WriteLine("7 - Заповнити готовими записами");
    Console.WriteLine("0 - Вихід");
    Console.Write("Ваш вибір: ");
    switch (Console.ReadLine())
    {
        case "1":
            PrintMedicines(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
            break;
        case "2":
            AddMedicine(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count, ref nextId);
            break;
        case "3":
            Search(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
            break;
        case "7":
            FillDemoData(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count, ref nextId);
            break;
        case "0": running = false; break;
        default: Console.WriteLine("Немає такого пункту."); break;
    }
    if (running)
    {
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
}
// Перевірка введення
static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string s = (Console.ReadLine() ?? "").Trim();
        if (s.Length > 0) return s;
        Console.WriteLine("Введіть текст!");
    }
}
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v;
        Console.WriteLine("Некоректне число!");
    }
}
static double ReadDouble(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v;
        Console.WriteLine("Некоректне число!");
    }
}
static bool ReadBool(string prompt)
{
    while (true)
    {
        string s = ReadText(prompt).ToLower();
        if (s == "так") return true;
        if (s == "ні") return false;
    }
}
static void Header()
{
    Console.WriteLine($"{"Код",5} {"Назва",-20} {"Виробник",-20} {"Форма",7} {"К-сть",7} {"Ціна",10} {"Днів",7} {"Рецепт",8}");
}
static void PrintRow(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int i)
{
    Console.WriteLine($"{ids[i],5} {names[i],-20} {manufacturers[i],-20} {formIds[i],7} {quantities[i],7} {prices[i],10:F2} {expiryDays[i],7} {(prescriptions[i] ? "так" : "ні"),8}");
}
static void PrintMedicines(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int count)
{
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    Header();
    for (int i = 0; i < count; i++) PrintRow(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, i);
    Console.WriteLine($"Кількість записів: {count}");
}
static void AddMedicine(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count, ref int nextId)
{
    if (count == ids.Length) { Console.WriteLine("Сховище заповнене!"); return; }
    names[count] = ReadText("Назва: ");
    manufacturers[count] = ReadText("Виробник: ");
    formIds[count] = ReadInt("Код форми: ", 1, int.MaxValue);
    quantities[count] = ReadInt("Кількість: ", 0, int.MaxValue);
    prices[count] = ReadDouble("Ціна: ", 0.01, 100000);
    expiryDays[count] = ReadInt("Термін (днів): ", 0, int.MaxValue);
    prescriptions[count] = ReadBool("За рецептом (так/ні): ");
    ids[count] = nextId++;
    count++;
    Console.WriteLine("Запис додано.");
}
static void FillDemoData(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count, ref int nextId)
{
    if (ids.Length - count < 6) { Console.WriteLine("Недостатньо місця."); return; }
    string[] letters = { "А", "Б", "В", "Г", "Д", "Е" };
    double[] demoPrices = { 85, 120, 65, 150, 95, 110 };
    int[] demoExpiry = { 25, 90, 15, 180, 30, 60 };
    int[] demoQuantities = { 20, 15, 30, 10, 25, 40 };
    for (int i = 0; i < 6; i++)
    {
        ids[count] = nextId++;
        names[count] = "Засіб " + letters[i];
        manufacturers[count] = "Виробник " + letters[i % 3];
        formIds[count] = i % 3 + 1;
        quantities[count] = demoQuantities[i];
        prices[count] = demoPrices[i];
        expiryDays[count] = demoExpiry[i];
        prescriptions[count] = i == 1 || i == 3;
        count++;
    }
    Console.WriteLine("Додано 6 записів.");
}
// Пошук за назвою або ціною
static void Search(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int count)
{
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    int mode = ReadInt("1 - назва, 2 - ціна: ", 1, 2);
    string query = "";
    double from = 0, to = 0;
    if (mode == 1) query = ReadText("Частина назви: ");
    else
    {
        from = ReadDouble("Від: ", 0, 100000);
        to = ReadDouble("До: ", 0, 100000);
        if (from > to) { Console.WriteLine("Неправильні межі."); return; }
    }
    int found = 0;
    for (int i = 0; i < count; i++)
    {
        if ((mode == 1 && names[i].Contains(query)) ||
            (mode == 2 && prices[i] >= from && prices[i] <= to))
        {
            if (found == 0) Header();
            PrintRow(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, i);
            found++;
        }
    }
    if (found == 0) Console.WriteLine("Нічого не знайдено.");
    else Console.WriteLine($"Знайдено: {found}");
}
