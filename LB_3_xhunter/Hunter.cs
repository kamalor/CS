namespace Lab3Hunter;

public class Hunter
{
    public const int ArrowPrice = 5;
    public const int HuntHealthCost = 10;
    public const int HuntReward = 15;

    public string Name { get; }
    public int Health { get; private set; }
    public int Gold { get; private set; }
    public int Arrows { get; private set; }
    public int Prey { get; private set; }

    public Hunter(string name, int health, int gold, int arrows)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ім'я мисливця не може бути порожнім.");
        }

        if (health < 0 || health > 100 || gold < 0 || arrows < 0)
        {
            throw new ArgumentException("Некоректні початкові ресурси мисливця.");
        }

        Name = name;
        Health = health;
        Gold = gold;
        Arrows = arrows;
        Prey = 0;
    }

    public bool Hunt()
    {
        if (Arrows <= 0)
        {
            Console.WriteLine("Полювання неможливе: немає стріл.");
            return false;
        }

        if (Health < HuntHealthCost)
        {
            Console.WriteLine("Полювання неможливе: недостатньо здоров'я.");
            return false;
        }

        if (Gold > int.MaxValue - HuntReward)
        {
            Console.WriteLine("Полювання неможливе: ліміт кількості золота.");
            return false;
        }

        // Спочатку перевірки, потім усі зміни стану.
        Arrows--;
        Health -= HuntHealthCost;
        Prey++;
        Gold += HuntReward;

        Console.WriteLine($"Успішне полювання! Здобич +1, золото +{HuntReward}.");
        Console.WriteLine($"Витрачено 1 стрілу та {HuntHealthCost} здоров'я.");
        return true;
    }

    public bool BuyArrows(int count)
    {
        if (count <= 0)
        {
            Console.WriteLine("Кількість стріл повинна бути більшою за нуль.");
            return false;
        }

        // Перевірка до множення також захищає від переповнення вартості.
        if (count > Gold / ArrowPrice)
        {
            Console.WriteLine("Купівля неможлива: недостатньо золота.");
            return false;
        }

        if (count > int.MaxValue - Arrows)
        {
            Console.WriteLine("Купівля неможлива: ліміт кількості стріл.");
            return false;
        }

        int cost = count * ArrowPrice;
        Gold -= cost;
        Arrows += count;

        Console.WriteLine($"Куплено стріл: {count}. Витрачено золота: {cost}.");
        return true;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Мисливець: {Name}");
        Console.WriteLine($"Здоров'я: {Health}; золото: {Gold}; стріли: {Arrows}; здобич: {Prey}");
    }
}
