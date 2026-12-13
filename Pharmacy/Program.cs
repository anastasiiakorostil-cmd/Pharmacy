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
const int CatCapacity = 20;
int[] catIds = new int[CatCapacity];
string[] catNames = new string[CatCapacity];
bool[] catActive = new bool[CatCapacity];
int catCount = 4, nextCatId = 5;
string[] initial = { "Таблетки", "Капсули", "Сироп", "Мазь" };
for (int i = 0; i < catCount; i++)
{
    catIds[i] = i + 1;
    catNames[i] = initial[i];
    catActive[i] = true;
}
bool running = true;
while (running)
{
    Console.WriteLine("=== АПТЕКА ===");
    Console.WriteLine("1 - Показати всі записи");
    Console.WriteLine("2 - Додати запис");
    Console.WriteLine("3 - Пошук");
    Console.WriteLine("4 - Змінити запис");
    Console.WriteLine("5 - Видалити запис");
    Console.WriteLine("6 - Підсумки");
    Console.WriteLine("7 - Заповнити готовими записами");
    Console.WriteLine("8 - Довідник форм випуску");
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
        case "4":
            EditMedicine(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
            break;
        case "5":
            DeleteMedicine(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count);
            break;
        case "6":
            ShowSummary(ids, prices, expiryDays, count);
            break;
        case "7":
            FillDemoData(ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count, ref nextId);
            break;
        case "8":
            DirectoryMenu(catIds, catNames, catActive, ref catCount, ref nextCatId);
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
// Пошук індексу за кодом
static int FindById(int[] ids, int count, int id)
{
    for (int i = 0; i < count; i++)
        if (ids[i] == id) return i;
    return -1;
}
static void EditMedicine(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int count)
{
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    int id = ReadInt("Код: ", 1, int.MaxValue);
    int i = FindById(ids, count, id);
    if (i == -1) { Console.WriteLine("Запису немає."); return; }
    // Enter зберігає поточне значення
    names[i] = EditText("Назва", names[i]);
    manufacturers[i] = EditText("Виробник", manufacturers[i]);
    formIds[i] = EditInt("Форма", formIds[i], 1);
    quantities[i] = EditInt("Кількість", quantities[i], 0);
    expiryDays[i] = EditInt("Термін", expiryDays[i], 0);
    while (true)
    {
        Console.Write($"Ціна [{prices[i]}]: ");
        string s = (Console.ReadLine() ?? "").Trim();
        if (s == "") break;
        if (double.TryParse(s, out double v) && v >= 0.01 && v <= 100000) { prices[i] = v; break; }
        Console.WriteLine("Некоректна ціна.");
    }
    while (true)
    {
        Console.Write($"Рецепт [{(prescriptions[i] ? "так" : "ні")}]: ");
        string s = (Console.ReadLine() ?? "").Trim().ToLower();
        if (s == "") break;
        if (s == "так" || s == "ні") { prescriptions[i] = s == "так"; break; }
        Console.WriteLine("Введіть так або ні.");
    }
    Console.WriteLine("Запис змінено.");
}
static string EditText(string label, string old)
{
    Console.Write($"{label} [{old}]: ");
    string s = (Console.ReadLine() ?? "").Trim();
    return s == "" ? old : s;
}
static int EditInt(string label, int old, int min)
{
    while (true)
    {
        Console.Write($"{label} [{old}]: ");
        string s = (Console.ReadLine() ?? "").Trim();
        if (s == "") return old;
        if (int.TryParse(s, out int v) && v >= min) return v;
        Console.WriteLine("Некоректне число.");
    }
}
// Видалення зі зсувом усіх масивів
static void DeleteMedicine(int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count)
{
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    int id = ReadInt("Код: ", 1, int.MaxValue);
    int index = FindById(ids, count, id);
    if (index == -1) { Console.WriteLine("Запису немає."); return; }
    if (!ReadBool($"Видалити {names[index]}? (так/ні): ")) { Console.WriteLine("Скасовано."); return; }
    for (int i = index; i < count - 1; i++)
    {
        ids[i] = ids[i + 1];
        names[i] = names[i + 1];
        manufacturers[i] = manufacturers[i + 1];
        formIds[i] = formIds[i + 1];
        quantities[i] = quantities[i + 1];
        prices[i] = prices[i + 1];
        expiryDays[i] = expiryDays[i + 1];
        prescriptions[i] = prescriptions[i + 1];
    }
    count--;
    Console.WriteLine($"Видалено. Залишилося: {count}");
}
// Усі підсумки за один прохід
static void CalculateSummary(int[] ids, double[] prices, int[] expiryDays, int count,
    out int total, out int expiring, out double min, out int minId,
    out double max, out int maxId, out double average)
{
    total = count;
    expiring = 0;
    min = max = average = 0;
    minId = maxId = 0;
    if (count == 0) return;
    min = max = prices[0];
    minId = maxId = ids[0];
    double sum = 0;
    for (int i = 0; i < count; i++)
    {
        if (expiryDays[i] >= 0 && expiryDays[i] <= 30) expiring++;
        if (prices[i] < min) { min = prices[i]; minId = ids[i]; }
        if (prices[i] > max) { max = prices[i]; maxId = ids[i]; }
        sum += prices[i];
    }
    average = sum / count;
}
static void ShowSummary(int[] ids, double[] prices, int[] expiryDays, int count)
{
    CalculateSummary(ids, prices, expiryDays, count, out int total,
        out int expiring, out double min, out int minId,
        out double max, out int maxId, out double average);
    if (total == 0) { Console.WriteLine("Сховище порожнє."); return; }
    Console.WriteLine($"Записів: {total}");
    Console.WriteLine($"Термін до 30 днів: {expiring}");
    Console.WriteLine($"Мінімум: {min:F2}, код {minId}");
    Console.WriteLine($"Максимум: {max:F2}, код {maxId}");
    Console.WriteLine($"Середня ціна: {average:F2}");
}

static int CategoryIndex(int[] catIds, int catCount, int id)
{
    for (int i = 0; i < catCount; i++)
        if (catIds[i] == id) return i;
    return -1;
}
static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
{
    int i = CategoryIndex(catIds, catCount, id);
    return i < 0 ? "(невідома)" : catNames[i];
}
static void AddCategory(int[] catIds, string[] catNames, bool[] catActive,
    ref int catCount, ref int nextCatId)
{
    if (catCount == catIds.Length) { Console.WriteLine("Довідник заповнений."); return; }
    string name = ReadText("Назва форми: ");
    // Перевірка повторення назви без урахування регістру
    for (int i = 0; i < catCount; i++)
        if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
        { Console.WriteLine("Така форма вже є."); return; }
    catIds[catCount] = nextCatId++;
    catNames[catCount] = name;
    catActive[catCount] = true;
    catCount++;
    Console.WriteLine("Форму додано.");
}
static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount, bool onlyActive)
{
    int shown = 0;
    for (int i = 0; i < catCount; i++)
        if (!onlyActive || catActive[i])
        {
            Console.WriteLine($"{catIds[i]} - {catNames[i]} ({(catActive[i] ? "активна" : "вимкнена")})");
            shown++;
        }
    if (shown == 0) Console.WriteLine("Немає доступних форм.");
}
static void DirectoryMenu(int[] catIds, string[] catNames, bool[] catActive,
    ref int catCount, ref int nextCatId)
{
    Console.WriteLine("1 - Перегляд, 2 - Додавання, 3 - Вимкнення");
    int choice = ReadInt("Вибір: ", 1, 3);
    if (choice == 1) PrintCategories(catIds, catNames, catActive, catCount, false);
    if (choice == 2) AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
    if (choice == 3)
    {
        PrintCategories(catIds, catNames, catActive, catCount, false);
        int i = CategoryIndex(catIds, catCount, ReadInt("Код форми: ", 1, int.MaxValue));
        if (i < 0) Console.WriteLine("Форми немає.");
        else { catActive[i] = false; Console.WriteLine("Форму вимкнено."); }
    }
}
