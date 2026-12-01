using System.Text;

namespace Lab3Hunter;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        RunGame();
    }

    public static void RunGame()
    {
        Hunter hunter = new Hunter("Олег", 100, 50, 5);

        Console.WriteLine("Мисливець");
        Console.WriteLine("Правила цієї версії: дозволене полювання завжди успішне.");
        Console.WriteLine($"Полювання: 1 стріла і {Hunter.HuntHealthCost} здоров'я.");
        Console.WriteLine($"Винагорода: 1 здобич і {Hunter.HuntReward} золота.");
        Console.WriteLine($"Ціна однієї стріли: {Hunter.ArrowPrice} золота.");
        hunter.PrintInfo();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 — полювати");
            Console.WriteLine("2 — купити стріли");
            Console.WriteLine("3 — переглянути інформацію");
            Console.WriteLine("0 — завершити");
            Console.Write("Оберіть дію: ");

            string? command = Console.ReadLine();

            if (command == null || command == "0")
            {
                break;
            }

            switch (command)
            {
                case "1":
                    hunter.Hunt();
                    hunter.PrintInfo();
                    break;

                case "2":
                    Console.Write("Скільки стріл купити: ");

                    if (int.TryParse(Console.ReadLine(), out int count))
                    {
                        hunter.BuyArrows(count);
                        hunter.PrintInfo();
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введіть ціле число.");
                    }

                    break;

                case "3":
                    hunter.PrintInfo();
                    break;

                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Підсумкова інформація:");
        hunter.PrintInfo();
    }
}
