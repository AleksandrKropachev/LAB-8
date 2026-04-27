using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<BusTrip> data =
            DatabaseHelper.Load();

        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n1.Показать");
            Console.WriteLine("2.Добавить");
            Console.WriteLine("3.Удалить");
            Console.WriteLine("4.Запросы");
            Console.WriteLine("0.Выход");

            string input = string.Empty;

            input = Console.ReadLine();

            if (!int.TryParse(input, out choice))
            {
                choice = -1;
            }

            if (choice == 1)
            {
                DatabaseHelper.Show(data);
            }
            else if (choice == 2)
            {
                if (DatabaseHelper.Add(data))
                {
                    DatabaseHelper.Save(data);
                }
            }
            else if (choice == 3)
            {
                if (DatabaseHelper.Delete(data))
                {
                    DatabaseHelper.Save(data);
                }
            }
            else if (choice == 4)
            {
                var list1 =
                    DatabaseHelper.GetByCity(data);

                DatabaseHelper.Show(list1);

                var list2 =
                    DatabaseHelper.GetCheap(data);

                DatabaseHelper.Show(list2);

                Console.WriteLine(
                    DatabaseHelper.GetMinPrice(data));

                Console.WriteLine(
                    DatabaseHelper.CountFuture(data));
            }
        }
    }
}
