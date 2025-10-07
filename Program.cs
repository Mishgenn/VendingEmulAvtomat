namespace Lab1;

using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Id { get; }
    public string Name { get; }
    public int Price { get; set; }
    public int Count { get; set; }

    public Product(string name, string id, int price, int count)
    {
        Name = name;
        Id = id;
        Price = price;
        Count = count;
    }
}

class Store
{
    private readonly Dictionary<string, string> names = new();
    private readonly Dictionary<string, Product> items = new();

    public int Count => names.Count;

    public bool Add(string name, string id, int price, int qty)
    {
        if (names.ContainsKey(name))
        {
            Console.WriteLine("Такой товар уже есть");
            return false;
        }
        names[name] = id;
        items[id] = new Product(name, id, price, qty);
        return true;
    }

    public bool Has(string id) => items.ContainsKey(id);
    public int PriceOf(string id) => items[id].Price;

    public bool TakeOne(string id)
    {
        if (items.TryGetValue(id, out var p) && p.Count > 0)
        {
            p.Count--;
            return true;
        }
        Console.WriteLine("Товар закончился.");
        return false;
    }

    public void Print()
    {
        if (names.Count == 0)
        {
            Console.WriteLine("Список товаров пуст\n");
            return;
        }

        Console.WriteLine("Товары в наличии:\n");
        foreach (var kv in names)
        {
            var name = kv.Key;
            var id = kv.Value;
            var p = items[id];
            Console.WriteLine($"Название: {name}      ID: {id}      Цена: {p.Price}       Количество: {p.Count}");
        }
    }
}

class MoneyBox
{
    private readonly List<int> coins = new();
    private readonly Dictionary<int, int> user = new();
    private readonly Dictionary<int, int> box = new();

    public string changeText { get; private set; } = "Ваша сдача: \n";
    public bool hasChange { get; private set; } = false;

    public int collected { get; private set; } = 0;
    public int userSum => coins.Sum(c => c * Get(user, c));

    private static int Get(Dictionary<int, int> m, int d) => m.TryGetValue(d, out var v) ? v : 0;
    private static void Add(Dictionary<int, int> m, int d, int k)
    {
        m.TryGetValue(d, out var v);
        m[d] = v + k;
    }

    public void ReadCoins()
    {
        var parts = (Console.ReadLine() ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .Distinct()
            .OrderByDescending(x => x);

        coins.Clear();
        user.Clear();
        box.Clear();

        foreach (var d in parts)
        {
            coins.Add(d);
            user[d] = 0;
            box[d] = 0;
        }
    }

    public void PrintCoins()
    {
        foreach (var d in coins) Console.Write($"{d} ");
        Console.WriteLine("\n");
    }

    public void AddCoins()
    {
        var t = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i + 1 < t.Length; i += 2)
        {
            int d = int.Parse(t[i]);
            int k = int.Parse(t[i + 1]);
            if (!coins.Contains(d))
            {
                coins.Add(d);
                coins.Sort((a, b) => b.CompareTo(a));
                user.TryAdd(d, 0);
                box.TryAdd(d, 0);
            }
            Add(user, d, k);
        }

        Console.WriteLine("Ваш баланс: ");
        int sum = 0;
        foreach (var d in coins)
        {
            Console.WriteLine($"Монет номиналом {d} = {Get(user, d)}");
            sum += d * Get(user, d);
        }
        Console.WriteLine($"Суммарный баланс = {sum}");
    }

    public bool TryBuy(int price)
    {
        if (userSum < price)
        {
            Console.WriteLine("Недостаточно средств!\n");
            return false;
        }

        int need = userSum - price;
        var avail = coins.ToDictionary(d => d, d => Get(user, d) + Get(box, d));
        var plan = coins.ToDictionary(d => d, d => 0);

        int rest = need;
        foreach (var d in coins)
        {
            int can = avail[d];
            int take = Math.Min(can, rest / d);
            if (take > 0)
            {
                plan[d] = take;
                rest -= take * d;
            }
        }

        if (rest != 0)
        {
            Console.WriteLine("Внесите больше монет разных номиналов, чем меньше номинал - тем лучше!\n");
            return false;
        }

        foreach (var d in coins)
        {
            box[d] = Get(box, d) + Get(user, d);
            user[d] = 0;
        }

        changeText = "Ваша сдача: \n";
        foreach (var d in coins)
        {
            int cnt = plan[d];
            for (int i = 0; i < cnt; i++)
            {
                box[d] -= 1;
                changeText += $"Монета, номиналом: {d}\n";
            }
        }

        collected += price;
        hasChange = true;
        return true;
    }

    public void GiveChange() {
        Console.WriteLine($"{changeText}");
        changeText = "Ваша сдача: \n";
        hasChange = false;
    }

    public void Collect(ref int total) {
        total += collected;
        Console.WriteLine($"Деньги успешно собраны. Собрано всего: {total}, Собрано сейчас: {collected} ");
        foreach (var d in coins) {
            box[d] = 0;
            user[d] = 0;
        }
        collected = 0;
    }
}

class Program
{
    static void Main(string[] args) {
        int total = 0;
        var store = new Store();
        var money = new MoneyBox();

        Console.Write("Введите номиналы монет по убыванию.\n");
        money.ReadCoins();

        PrintMenu();

        bool run = true;
        while (run) {
            string cmd = Console.ReadLine() ?? "";
            switch (cmd) {
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;

                case "1":
                    store.Print();
                    break;

                case "2":
                    if (money.hasChange) {
                        Console.WriteLine("Сначала получите сдачу! П.4!");
                        break;
                    }
                    Console.WriteLine("Вставьте монеты номинала:");
                    money.PrintCoins();
                    Console.WriteLine("Введите в консоль номинал монет, затем количество через пробел");
                    money.AddCoins();
                    break;

                case "3":
                    if (money.hasChange) {
                        Console.WriteLine("Сначала получите сдачу! П.4!");
                        break;
                    }
                    Console.WriteLine("Введите ID товара, который вы хотите купить\n");
                    string id = Console.ReadLine() ?? "";
                    if (!store.Has(id))
                    {
                        break;
                    }
                    int price = store.PriceOf(id);
                    if (money.TryBuy(price) && store.TakeOne(id))
                        Console.WriteLine("Товар успешно куплен! Чтобы продолжить покупки обязательно получите сдачу!\n");
                    break;

                case "4":
                    money.GiveChange();
                    break;

                case "5":
                    bool admin = true;
                    while (admin)
                    {
                        Console.WriteLine("Выберите команду:\n1. Добавить товары\n2. Забрать деньги из автомата\n3. Выход из админки\n");
                        string a = Console.ReadLine() ?? "";
                        switch (a)
                        {
                            default:
                                Console.WriteLine("Неизвестная команда, ошибка");
                                break;
                            case "1":
                                Console.WriteLine("Введите через пробел: Название товара, ID товара, Стоимость товара, Количество единиц товара.");
                                var parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                if (parts.Length >= 4 &&
                                    int.TryParse(parts[2], out int p) &&
                                    int.TryParse(parts[3], out int q))
                                {
                                    if (store.Add(parts[0], parts[1], p, q))
                                        Console.WriteLine("Товар успешно добавлен");
                                }
                                else
                                {
                                    Console.WriteLine("Неверный формат данных");
                                }
                                break;
                            case "2":
                                Console.WriteLine("Убедитесь, что автоматом сейчас никто не пользуется!\n Собрать деньги? y/n");
                                string yn = Console.ReadLine() ?? "";
                                if (yn == "y") money.Collect(ref total);
                                else Console.WriteLine("Операция отменена");
                                break;
                            case "3":
                                Console.WriteLine("Вы вышли из админ режима");
                                admin = false;
                                break;
                        }
                    }
                    break;

                case "6":
                    run = false;
                    break;
            }

            if (run) PrintMenu();
        }
    }

    static void PrintMenu()
    {
        Console.Write("Введите цифру команды.\n" +
                      "1. Посмотреть список доступных товаров с их ценами и количеством.\n" +
                      "2. Вставить монеты разных номиналов.\n" +
                      "3. Выбрать товар.\n" +
                      "4. Получить сдачу.\n" +
                      "5. Администраторский режим.\n" +
                      "6. Выход\n");
    }
}
