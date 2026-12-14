using System;
using System.Text;
using System.IO;
using System.Globalization;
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
const int UserCapacity = 30;
int[] userIds = new int[UserCapacity];
string[] logins = new string[UserCapacity];
int[] hashes = new int[UserCapacity];
string[] fullNames = new string[UserCapacity];
string[] roles = new string[UserCapacity];
bool[] userActive = new bool[UserCapacity];
int userCount = 0, nextUserId = 1;
Console.WriteLine("Папка даних: " + AppContext.BaseDirectory);
Console.WriteLine(PathTo("records.txt"));
bool dirty = false;
Console.WriteLine(PathTo("categories.txt"));
Console.WriteLine(PathTo("users.txt"));
LoadAll();
while (true)
{
    if (userCount == 0)
    {
        userIds[0] = nextUserId++;
        logins[0] = "admin";
        hashes[0] = PasswordHash("admin123");
        fullNames[0] = "Адміністратор";
        roles[0] = "адміністратор";
        userActive[0] = true;
        userCount++;
        dirty = true;
    }
    Console.WriteLine("=== ВХІД В АПТЕКУ ===");
    Console.WriteLine("1 - Увійти");
    Console.WriteLine("2 - Зареєструватися");
    Console.WriteLine("0 - Завершити програму");
    string choice = Console.ReadLine();
    if (choice == "0")
    {
        if (dirty && ReadBool("Зберегти зміни? (так/ні): ") && !SaveAll()) continue;
        break;
    }
    if (choice == "2") { Register(); continue; }
    if (choice != "1") continue;
    int currentUser = Login();
    if (currentUser < 0) continue;
    Console.WriteLine($"Вхід виконано: {fullNames[currentUser]}");
    bool admin = roles[currentUser] == "адміністратор";
    bool running = true;
    while (running)
    {
        Console.WriteLine("=== АПТЕКА ===");
        Console.WriteLine($"Роль: {roles[currentUser]}");
        Console.WriteLine("1 - Показати всі записи");
        if (admin) Console.WriteLine("2 - Додати запис");
        Console.WriteLine("3 - Пошук");
        if (admin) Console.WriteLine("4 - Змінити запис");
        if (admin) Console.WriteLine("5 - Видалити запис");
        Console.WriteLine("6 - Зведена таблиця");
        if (admin) Console.WriteLine("12 - Заповнити готовими записами");
        if (admin) Console.WriteLine("13 - Довідник форм випуску");
        if (admin) Console.WriteLine("7 - Зберегти у файл");
        if (admin) Console.WriteLine("8 - Завантажити з файлу");
        Console.WriteLine("9 - Підсумки");
        if (admin) Console.WriteLine("10 - Дослід з кодами символів");
        Console.WriteLine("11 - Змінити пароль");
        Console.WriteLine("0 - Вийти з облікового запису");
        Console.Write("Ваш вибір: ");
        switch (Console.ReadLine())
        {
            case "1":
                PrintMedicines(catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
                break;
            case "2":
                AddMedicine(admin, catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count, ref nextId);
                break;
            case "3":
                Search(catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
                break;
            case "4":
                EditMedicine(admin, catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, count);
                break;
            case "5":
                DeleteMedicine(admin, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count);
                break;
            case "6":
                if (count == 0) { Console.WriteLine("Сховище порожнє."); break; }
                int mode = ReadInt("1 - Кількість записів, 2 - Сума цін: ", 1, 2);
                PrintGrid(BuildGrid(catIds, catCount, formIds, prescriptions, prices, count, mode == 2), catNames);
                break;
            case "9":
                ShowSummary(ids, prices, expiryDays, count);
                break;
            case "7": if (RequireAdmin(admin)) SaveAll(); break;
            case "8":
                if (RequireAdmin(admin) && (!dirty || ReadBool("Відкинути незбережені зміни? (так/ні): ")))
                { LoadAll(); running = false; }
                break;
            case "12":
                FillDemoData(admin, catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, ref count, ref nextId);
                break;
            case "13":
                DirectoryMenu(admin, catIds, catNames, catActive, ref catCount, ref nextCatId);
                break;
            case "10": if (RequireAdmin(admin)) TextExperiment(); break;
            case "11": ChangePassword(currentUser); break;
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
}
// Перевірка введення
static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string s = Normalize(Console.ReadLine());
        if (s.Length <= 100 && ValidName(s)) return s;
        Console.WriteLine("Введіть назву до 100 символів, щонайменше дві літери.");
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
        Console.Write(prompt);
        string s = Normalize(Console.ReadLine()).ToLower();
        if (s == "так") return true;
        if (s == "ні") return false;
        Console.WriteLine("Введіть так або ні.");
    }
}
static void Header()
{
    Console.WriteLine($"{"Код",5} {"Назва",-20} {"Виробник",-20} {"Форма",15} {"К-сть",7} {"Ціна",10} {"Днів",7} {"Рецепт",8}");
}
static void PrintRow(int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int i)
{
    Console.WriteLine($"{ids[i],5} {Fit(names[i], 20)} {Fit(manufacturers[i], 20)} {Fit(CategoryName(catIds, catNames, catCount, formIds[i]), 15)} {quantities[i],7} {prices[i],10:F2} {expiryDays[i],7} {(prescriptions[i] ? "так" : "ні"),8}");
}
static void PrintMedicines(int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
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
    for (int i = 0; i < count; i++) PrintRow(catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, i);
    Console.WriteLine($"Кількість записів: {count}");
}
void AddMedicine(bool admin, int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count, ref int nextId)
{
    if (!RequireAdmin(admin)) return;
    if (count == ids.Length) { Console.WriteLine("Сховище заповнене!"); return; }
    int form = ChooseCategory(catIds, catNames, catActive, catCount, 0);
    if (form == 0) return;
    names[count] = ReadText("Назва: ");
    manufacturers[count] = ReadText("Виробник: ");
    formIds[count] = form;
    quantities[count] = ReadInt("Кількість: ", 0, int.MaxValue);
    prices[count] = ReadDouble("Ціна: ", 0.01, 100000);
    expiryDays[count] = ReadInt("Термін (днів): ", 0, int.MaxValue);
    prescriptions[count] = ReadBool("За рецептом (так/ні): ");
    ids[count] = nextId++;
    count++;
    dirty = true; Console.WriteLine("Запис додано.");
}
void FillDemoData(bool admin, int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count, ref int nextId)
{
    if (!RequireAdmin(admin)) return;
    if (ids.Length - count < 6) { Console.WriteLine("Недостатньо місця."); return; }
    int[] active = new int[catCount];
    int activeCount = 0;
    for (int i = 0; i < catCount; i++)
        if (catActive[i]) active[activeCount++] = catIds[i];
    if (activeCount == 0) { Console.WriteLine("Немає активних форм."); return; }
    string[] letters = { "А", "Б", "В", "Г", "Д", "Е" };
    double[] demoPrices = { 85, 120, 65, 150, 95, 110 };
    int[] demoExpiry = { 25, 90, 15, 180, 30, 60 };
    int[] demoQuantities = { 20, 15, 30, 10, 25, 40 };
    for (int i = 0; i < 6; i++)
    {
        ids[count] = nextId++;
        names[count] = "Засіб " + letters[i];
        manufacturers[count] = "Виробник " + letters[i % 3];
        formIds[count] = active[i % activeCount];
        quantities[count] = demoQuantities[i];
        prices[count] = demoPrices[i];
        expiryDays[count] = demoExpiry[i];
        prescriptions[count] = i == 1 || i == 3;
        count++;
        dirty = true;
    }
    Console.WriteLine("Додано 6 записів.");
}
// Пошук за назвою або ціною
static void Search(int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int count)
{
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    int mode = ReadInt("1 - текст, 2 - ціна: ", 1, 2);
    string query = "";
    int textMode = 1;
    double from = 0, to = 0;
    if (mode == 1)
    {
        Console.Write("Пошуковий запит: ");
        query = Normalize(Console.ReadLine());
        if (query.Length == 0) { Console.WriteLine("Порожній запит."); return; }
        textMode = ReadInt("1 - будь-де, 2 - з початку: ", 1, 2);
    }
    else
    {
        from = ReadDouble("Від: ", 0, 100000);
        to = ReadDouble("До: ", 0, 100000);
        if (from > to) { Console.WriteLine("Неправильні межі."); return; }
    }
    int found = 0;
    for (int i = 0; i < count; i++)
    {
        string fields = "";
        if (mode == 1)
        {
            if (Matches(names[i], query, textMode)) fields = "Назва";
            if (Matches(manufacturers[i], query, textMode))
            {
                if (fields != "") fields += ", ";
                fields += "Виробник";
            }
            if (Matches(CategoryName(catIds, catNames, catCount, formIds[i]), query, textMode))
            {
                if (fields != "") fields += ", ";
                fields += "Форма випуску";
            }
        }
        if ((mode == 1 && fields != "") ||
            (mode == 2 && prices[i] >= from && prices[i] <= to))
        {
            if (found == 0) Header();
            PrintRow(catIds, catNames, catActive, catCount, ids, names, manufacturers, formIds, quantities, prices, expiryDays, prescriptions, i);
            if (mode == 1) Console.WriteLine($"Збіг: {fields}");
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
void EditMedicine(bool admin, int[] catIds, string[] catNames, bool[] catActive, int catCount, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, int count)
{
    if (!RequireAdmin(admin)) return;
    if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
    int id = ReadInt("Код: ", 1, int.MaxValue);
    int i = FindById(ids, count, id);
    if (i == -1) { Console.WriteLine("Запису немає."); return; }
    // Enter зберігає поточне значення
    names[i] = EditText("Назва", names[i]);
    manufacturers[i] = EditText("Виробник", manufacturers[i]);
    formIds[i] = ChooseCategory(catIds, catNames, catActive, catCount, formIds[i]);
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
    dirty = true; Console.WriteLine("Запис змінено.");
}
static string EditText(string label, string old)
{
    while (true)
    {
        Console.Write($"{label} [{old}]: ");
        string s = Normalize(Console.ReadLine());
        if (s == "") return old;
        if (s.Length <= 100 && ValidName(s)) return s;
        Console.WriteLine("Некоректна назва.");
    }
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
void DeleteMedicine(bool admin, int[] ids,
    string[] names,
    string[] manufacturers,
    int[] formIds,
    int[] quantities,
    double[] prices,
    int[] expiryDays,
    bool[] prescriptions, ref int count)
{
    if (!RequireAdmin(admin)) return;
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
    dirty = true; Console.WriteLine($"Видалено. Залишилося: {count}");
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
void AddCategory(int[] catIds, string[] catNames, bool[] catActive,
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
    dirty = true; Console.WriteLine("Форму додано.");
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
void DirectoryMenu(bool admin, int[] catIds, string[] catNames, bool[] catActive,
    ref int catCount, ref int nextCatId)
{
    if (!RequireAdmin(admin)) return;
    Console.WriteLine("1 - Перегляд, 2 - Додавання, 3 - Вимкнення");
    int choice = ReadInt("Вибір: ", 1, 3);
    if (choice == 1) PrintCategories(catIds, catNames, catActive, catCount, false);
    if (choice == 2) AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
    if (choice == 3)
    {
        PrintCategories(catIds, catNames, catActive, catCount, false);
        int i = CategoryIndex(catIds, catCount, ReadInt("Код форми: ", 1, int.MaxValue));
        if (i < 0) Console.WriteLine("Форми немає.");
        else { dirty = true; catActive[i] = false; Console.WriteLine("Форму вимкнено."); }
    }
}

static int ChooseCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount, int old)
{
    PrintCategories(catIds, catNames, catActive, catCount, true);
    bool any = false;
    for (int i = 0; i < catCount; i++) if (catActive[i]) any = true;
    if (!any) return old;
    while (true)
    {
        Console.Write(old == 0 ? "Код форми: " : $"Форма [{CategoryName(catIds, catNames, catCount, old)}] (Enter - без змін): ");
        string input = (Console.ReadLine() ?? "").Trim();
        if (old != 0 && input == "") return old;
        if (int.TryParse(input, out int id))
        {
            int i = CategoryIndex(catIds, catCount, id);
            if (i >= 0 && catActive[i]) return id;
        }
        Console.WriteLine("Виберіть активну форму.");
    }
}
static double[,] BuildGrid(int[] catIds, int catCount, int[] formIds,
    bool[] prescriptions, double[] prices, int count, bool sumPrices)
{
    double[,] grid = new double[catCount, 2];
    // Рядок - форма випуску, стовпець - ознака рецепта
    for (int k = 0; k < count; k++)
    {
        int row = CategoryIndex(catIds, catCount, formIds[k]);
        int col = prescriptions[k] ? 1 : 0;
        if (row >= 0) grid[row, col] += sumPrices ? prices[k] : 1;
    }
    return grid;
}
static void PrintGrid(double[,] grid, string[] catNames)
{
    int rows = grid.GetLength(0), cols = grid.GetLength(1);
    if (rows == 0) { Console.WriteLine("Довідник порожній."); return; }
    double[] colTotals = new double[cols];
    double grandTotal = 0;
    Console.WriteLine($"{"Форма",-20}{"Без рецепта",15}{"За рецептом",15}{"Разом",15}");
    for (int i = 0; i < rows; i++)
    {
        double rowTotal = 0;
        Console.Write($"{Fit(catNames[i], 20)}");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{grid[i, j],15:F2}");
            rowTotal += grid[i, j];
            colTotals[j] += grid[i, j];
        }
        Console.WriteLine($"{rowTotal,15:F2}");
        grandTotal += rowTotal;
    }
    double colSum = 0;
    Console.Write($"{"Разом",-20}");
    for (int j = 0; j < cols; j++)
    {
        Console.Write($"{colTotals[j],15:F2}");
        colSum += colTotals[j];
    }
    Console.WriteLine($"{grandTotal,15:F2}");
    Console.WriteLine($"Сума рядків: {grandTotal:F2}; сума стовпців: {colSum:F2}");
    Console.WriteLine(Math.Abs(grandTotal - colSum) < 0.000001 ? "Підсумки збігаються." : "Помилка підсумків.");
}

static string Normalize(string input)
{
    if (input == null) return "";
    string result = input.Trim();
    while (result.Contains("  "))
        result = result.Replace("  ", " ");
    return result;
}
static bool ValidName(string value)
{
    int letters = 0;
    for (int i = 0; i < value.Length; i++)
    {
        char c = value[i];
        if (char.IsLetter(c)) letters++;
        else if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
    }
    return letters >= 2;
}

static string Fit(string value, int width)
{
    if (value.Length <= width) return value.PadRight(width);
    return value.Substring(0, width - 1) + "…";
}

static bool Matches(string value, string query, int mode)
{
    if (mode == 2)
        return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
    return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
}

static void TextExperiment()
{
    Console.Write("Введіть рядок: ");
    string s = Console.ReadLine() ?? "";
    int count = 0;
    Console.WriteLine("Символ | Код Unicode | Байти UTF-8");
    for (int i = 0; i < s.Length; i++)
    {
        int length = char.IsSurrogatePair(s, i) ? 2 : 1;
        string symbol = s.Substring(i, length);
        int code = length == 2 ? char.ConvertToUtf32(s, i) : (int)s[i];
        Console.WriteLine($"{(symbol == " " ? "пробіл" : symbol)} | {code} | {Encoding.UTF8.GetByteCount(symbol)}");
        count++;
        i += length - 1;
    }
    Console.WriteLine($"Символів: {count}; байтів: {Encoding.UTF8.GetByteCount(s)}");
}
static int PasswordHash(string password)
{
    int hash = 7;
    for (int i = 0; i < password.Length; i++)
        hash = unchecked(hash * 31 + (int)password[i]);
    return hash;
}
static string ReadPassword(string prompt)
{
    Console.Write(prompt);
    string password = "";
    while (true)
    {
        ConsoleKeyInfo key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            return password;
        }
        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
            {
                password = password.Substring(0, password.Length - 1);
                Console.Write("\b \b");
            }
        }
        else if (!char.IsControl(key.KeyChar))
        {
            password += key.KeyChar;
            Console.Write("*");
        }
    }
}
bool Register()
{
    if (userCount == UserCapacity)
    {
        Console.WriteLine("Сховище користувачів заповнене.");
        return false;
    }
    Console.Write("Логін: ");
    string login = Normalize(Console.ReadLine());
    if (login.Length < 3 || login.Length > 20 || (login.Contains(" ") || login.Contains(";")))
    {
        Console.WriteLine("Логін: від 3 до 20 символів без пробілів.");
        return false;
    }
    for (int i = 0; i < userCount; i++)
        if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Такий логін уже зайнятий.");
            return false;
        }
    string password = ReadPassword("Пароль: ");
    if (password.Length < 4)
    {
        Console.WriteLine("Пароль закороткий.");
        return false;
    }
    string fullName = ReadText("Прізвище та ім'я: ");
    userIds[userCount] = nextUserId++;
    logins[userCount] = login;
    hashes[userCount] = PasswordHash(password);
    fullNames[userCount] = fullName;
    roles[userCount] = "користувач";
    userActive[userCount] = true;
    userCount++;
    dirty = true; Console.WriteLine($"Користувача {login} створено.");
    return true;
}
int Login()
{
    Console.Write("Логін: ");
    string login = Normalize(Console.ReadLine());
    int hash = PasswordHash(ReadPassword("Пароль: "));
    for (int i = 0; i < userCount; i++)
        if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
            && hashes[i] == hash && userActive[i])
            return i;
    Console.WriteLine("Неправильний логін або пароль.");
    return -1;
}
static bool RequireAdmin(bool admin)
{
    if (admin) return true;
    Console.WriteLine("Доступ заборонено.");
    return false;
}
void ChangePassword(int index)
{
    if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[index])
    {
        Console.WriteLine("Неправильний пароль.");
        return;
    }
    string password = ReadPassword("Новий пароль: ");
    string repeat = ReadPassword("Повторіть новий пароль: ");
    if (password.Length < 4 || password != repeat)
    {
        Console.WriteLine("Паролі не збігаються або закороткі.");
        return;
    }
    dirty = true; hashes[index] = PasswordHash(password);
    Console.WriteLine("Пароль змінено.");
}

static string PathTo(string name)
{
    return Path.Combine(AppContext.BaseDirectory, name);
}
bool SaveRecords()
{
    string[] lines = new string[count];
    for (int i = 0; i < count; i++)
        lines[i] = ids[i] + ";" + names[i] + ";" + manufacturers[i] + ";" +
            formIds[i] + ";" + quantities[i] + ";" +
            prices[i].ToString(CultureInfo.InvariantCulture) + ";" +
            expiryDays[i] + ";" + prescriptions[i];
    return WriteLines("records.txt", lines);
}
static bool WriteLines(string name, string[] lines)
{
    try
    {
        File.WriteAllLines(PathTo(name), lines, Encoding.UTF8);
        Console.WriteLine($"{name}: збережено {lines.Length} рядків.");
        return true;
    }
    catch (IOException e) { Console.WriteLine(e.Message); return false; }
    catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); return false; }
}

static string[] ReadLines(string name)
{
    try
    {
        if (!File.Exists(PathTo(name)))
        {
            Console.WriteLine($"{name}: файл ще не існує.");
            return null;
        }
        return File.ReadAllLines(PathTo(name), Encoding.UTF8);
    }
    catch (IOException e) { Console.WriteLine(e.Message); return null; }
    catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); return null; }
}
void LoadRecords()
{
    string[] lines = ReadLines("records.txt");
    if (lines == null) return;
    count = 0;
    nextId = 1;
    for (int i = 0; i < lines.Length && count < Capacity; i++)
    {
        if (lines[i].Trim() == "") continue;
        string[] a = lines[i].Split(';');
        if (a.Length != 8 || !int.TryParse(a[0], out int id) || id <= 0 || id == int.MaxValue ||
            !ValidName(a[1]) || !ValidName(a[2]) ||
            !int.TryParse(a[3], out int form) || CategoryIndex(catIds, catCount, form) < 0 ||
            !int.TryParse(a[4], out int qty) || qty < 0 ||
            !double.TryParse(a[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || !(price >= 0.01 && price <= 100000) ||
            !int.TryParse(a[6], out int days) || days < 0 ||
            !bool.TryParse(a[7], out bool recipe) || FindById(ids, count, id) >= 0)
        { Console.WriteLine($"Пропущено рядок {i + 1}."); continue; }
        ids[count] = id;
        names[count] = a[1];
        manufacturers[count] = a[2];
        formIds[count] = form;
        quantities[count] = qty;
        prices[count] = price;
        expiryDays[count] = days;
        prescriptions[count] = recipe;
        count++;
        if (id >= nextId) nextId = id + 1;
    }
    Console.WriteLine($"Завантажено записів: {count}.");
}

bool SaveAll()
{
    string[] categories = new string[catCount];
    for (int i = 0; i < catCount; i++)
        categories[i] = catIds[i] + ";" + catNames[i] + ";" + catActive[i];
    string[] users = new string[userCount];
    for (int i = 0; i < userCount; i++)
        users[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";" +
            fullNames[i] + ";" + roles[i] + ";" + userActive[i];
    bool a = WriteLines("categories.txt", categories);
    bool b = SaveRecords();
    bool c = WriteLines("users.txt", users);
    if (a && b && c) { dirty = false; return true; }
    return false;
}
void LoadAll()
{
    LoadCategories();
    LoadRecords();
    LoadUsers();
    dirty = false;
}
void LoadCategories()
{
    string[] lines = ReadLines("categories.txt");
    if (lines == null) return;
    catCount = 0;
    nextCatId = 1;
    for (int i = 0; i < lines.Length && catCount < CatCapacity; i++)
    {
        if (lines[i].Trim() == "") continue;
        string[] a = lines[i].Split(';');
        if (a.Length != 3 || !int.TryParse(a[0], out int id) || id <= 0 || id == int.MaxValue ||
            !ValidName(a[1]) || !bool.TryParse(a[2], out bool active) || CategoryIndex(catIds, catCount, id) >= 0)
        { Console.WriteLine($"Пропущено рядок довідника {i + 1}."); continue; }
        catIds[catCount] = id;
        catNames[catCount] = a[1];
        catActive[catCount] = active;
        catCount++;
        if (id >= nextCatId) nextCatId = id + 1;
    }
    Console.WriteLine($"Завантажено форм: {catCount}.");
}
void LoadUsers()
{
    string[] lines = ReadLines("users.txt");
    if (lines == null) return;
    userCount = 0;
    nextUserId = 1;
    for (int i = 0; i < lines.Length && userCount < UserCapacity; i++)
    {
        if (lines[i].Trim() == "") continue;
        string[] a = lines[i].Split(';');
        if (a.Length != 6 || !int.TryParse(a[0], out int id) || id <= 0 || id == int.MaxValue ||
            a[1].Length < 3 || a[1].Length > 20 || a[1].Contains(" ") ||
            !int.TryParse(a[2], out int hash) || !ValidName(a[3]) ||
            (a[4] != "адміністратор" && a[4] != "користувач") || !bool.TryParse(a[5], out bool active))
        { Console.WriteLine($"Пропущено рядок користувачів {i + 1}."); continue; }
        bool duplicate = false;
        for (int j = 0; j < userCount; j++)
            if (userIds[j] == id || string.Equals(logins[j], a[1], StringComparison.OrdinalIgnoreCase)) duplicate = true;
        if (duplicate) continue;
        userIds[userCount] = id;
        logins[userCount] = a[1];
        hashes[userCount] = hash;
        fullNames[userCount] = a[3];
        roles[userCount] = a[4];
        userActive[userCount] = active;
        userCount++;
        if (id >= nextUserId) nextUserId = id + 1;
    }
    Console.WriteLine($"Завантажено користувачів: {userCount}.");
}
