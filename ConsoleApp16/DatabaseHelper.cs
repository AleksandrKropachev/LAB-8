
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class DatabaseHelper
{
    private static string _filePath = "bus.dat";

    // ===== ЗАГРУЗКА =====
    public static List<BusTrip> Load()
    {
        List<BusTrip> list = new List<BusTrip>();

        int id = 0;
        string dest = string.Empty;
        long ticks = 0;
        int platform = 0;
        double price = 0.0;
        DateTime time = DateTime.MinValue;

        try
        {
            if (!File.Exists(_filePath))
            {
                return list;
            }

            using (FileStream fs =
                new FileStream(_filePath,
                FileMode.Open))
            using (BinaryReader br =
                new BinaryReader(fs))
            {
                while (fs.Position < fs.Length)
                {
                    id = br.ReadInt32();
                    dest = br.ReadString();
                    ticks = br.ReadInt64();
                    platform = br.ReadInt32();
                    price = br.ReadDouble();

                    time = new DateTime(ticks);

                    list.Add(new BusTrip(
                        id,
                        dest,
                        time,
                        platform,
                        price));
                }
            }
        }
        catch
        {
            Console.WriteLine("Ошибка чтения!");
        }

        return list;
    }

    // ===== СОХРАНЕНИЕ =====
    public static void Save(List<BusTrip> data)
    {
        int i = 0;

        try
        {
            using (FileStream fs =
                new FileStream(_filePath,
                FileMode.Create))
            using (BinaryWriter bw =
                new BinaryWriter(fs))
            {
                for (i = 0; i < data.Count; i++)
                {
                    bw.Write(data[i].Id);
                    bw.Write(data[i].Destination);
                    bw.Write(
                        data[i].DepartureTime.Ticks);
                    bw.Write(data[i].Platform);
                    bw.Write(data[i].Price);
                }
            }
        }
        catch
        {
            Console.WriteLine("Ошибка записи!");
        }
    }

    // ===== ВЫВОД =====
    public static void Show(List<BusTrip> data)
    {
        int i = 0;

        if (data.Count == 0)
        {
            Console.WriteLine("Список пуст");
            return;
        }
        Console.Write(
            "---------------------------------");
        Console.WriteLine(
            "--------------------------");

        Console.WriteLine(
            "{0,-5} {1,-15} {2,-16} {3,-10} {4,-10}",
            "| ID  ",
            "| Город    |",
            "  Дата ",
            "  | Платф  |",
            "Цена |");

        Console.Write(
            "---------------------------------");
        Console.WriteLine(
            "--------------------------");

        for (i = 0; i < data.Count; i++)
        {
            Console.WriteLine(data[i]);
        }
        Console.Write(
            "---------------------------------");
        Console.WriteLine(
            "--------------------------");
    }

    // ===== ДОБАВЛЕНИЕ =====
    public static bool Add(
        List<BusTrip> data)
    {
        int id = 0;
        string city = string.Empty;
        DateTime time = DateTime.MinValue;
        int platform = 0;
        double price = 0.0;
        string input = string.Empty;

        Console.Write("ID: ");
        input = Console.ReadLine();

        if (!int.TryParse(input, out id))
        {
            Console.WriteLine("Ошибка ID");
            return false;
        }

        if (data.Any(x => x.Id == id))
        {
            Console.WriteLine("ID уже есть!");
            return false;
        }

        Console.Write("Город: ");
        city = Console.ReadLine();

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("Ошибка города");
            return false;
        }

        Console.Write("Дата: ");
        input = Console.ReadLine();

        if (!DateTime.TryParse(input, out time))
        {
            Console.WriteLine("Ошибка даты");
            return false;
        }

        Console.Write("Платформа: ");
        input = Console.ReadLine();

        if (!int.TryParse(input, out platform))
        {
            Console.WriteLine("Ошибка платформы");
            return false;
        }

        Console.Write("Цена: ");
        input = Console.ReadLine();

        if (!double.TryParse(input, out price))
        {
            Console.WriteLine("Ошибка цены");
            return false;
        }

        BusTrip trip = new BusTrip(
            id,
            city,
            time,
            platform,
            price);

        data.Add(trip);

        return true;
    }

    // ===== УДАЛЕНИЕ =====
    public static bool Delete(List<BusTrip> data)
    {
        int id = 0;
        string input = string.Empty;

        Console.Write("ID: ");
        input = Console.ReadLine();

        if (!int.TryParse(input, out id))
        {
            Console.WriteLine("Ошибка ID");
            return false;
        }

        BusTrip item = null;

        item = data.FirstOrDefault(
            x => x.Id == id);

        if (item == null)
        {
            Console.WriteLine("Не найдено");
            return false;
        }

        data.Remove(item);

        return true;
    }

    // ===== LINQ =====
    public static List<BusTrip> GetByCity(
        List<BusTrip> data)
    {
        string city = string.Empty;

        Console.Write("Город: ");
        city = Console.ReadLine();

        return data.Where(
            x => x.Destination == city)
            .ToList();
    }

    public static List<BusTrip> GetCheap(
        List<BusTrip> data)
    {
        double price = 0.0;
        string input = string.Empty;

        Console.Write("Цена: ");
        input = Console.ReadLine();
        Console.WriteLine("Рейсы дешевле : ");

        if (!double.TryParse(input, out price))
        {
            return new List<BusTrip>();
        }

        return data.Where(
            x => x.Price < price)
            .ToList();
    }

    public static double GetMinPrice(
        List<BusTrip> data)
    {
        double result = 0.0;

        if (data.Count > 0)
        {
            result = data.Min(x => x.Price);
        }
        Console.Write("Самая дешевая цена : ");
        return result;
    }

    public static int CountFuture(
        List<BusTrip> data)
    {
        Console.Write("Количество возможнхы рейсов : ");
        return data.Count(
            x => x.DepartureTime >
                 DateTime.Now);
    }
}
