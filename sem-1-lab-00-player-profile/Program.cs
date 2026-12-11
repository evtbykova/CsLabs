using System;

class Program
{
    static void Main()
    {
        Console.Write("Введи имя персонажа: ");
        string name = Console.ReadLine();

        Console.Write("Введи класс (воин/маг/лучник): ");
        string playerClass = Console.ReadLine();

        Console.Write("Введи свой уровень: ");
        string levelText = Console.ReadLine();
        int level = int.Parse(levelText);

        Console.Write("Введи своё здоровье: ");
        string hpText = Console.ReadLine();
        int hp = int.Parse(hpText);

        // простая арифметика, чтобы показать работу с числами
        int maxHp = hp + level * 5;

        Console.WriteLine();
        Console.WriteLine("=== ТВОЯ КАРТОЧКА ИГРОКА ===");
        Console.WriteLine("Имя: " + name);
        Console.WriteLine("Класс: " + playerClass);
        Console.WriteLine("Уровень: " + level);
        Console.WriteLine("Здоровье: " + hp);
        Console.WriteLine("Макс.HP: " + maxHp);
        Console.WriteLine("============================");
        Console.WriteLine();
        Console.WriteLine("Нажми Enter...");
        Console.ReadLine();
    }
}