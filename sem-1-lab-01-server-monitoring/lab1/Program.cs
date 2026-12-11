using System;

namespace sem_1_lab_01_server_monitoring
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("=== Мониторинг игрового сервера ===");
            Console.WriteLine();

            // Ввод
            Console.Write("Название сервера: ");
            string serverName = Console.ReadLine();

            Console.Write("Онлайн-игроков: ");
            short onlinePlayers = Convert.ToInt16(Console.ReadLine());

            Console.Write("Максимальная вместимость: ");
            int maxCapacity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Загрузка CPU (%): ");
            float cpuLoad = Convert.ToSingle(Console.ReadLine());

            Console.Write("Загрузка RAM (%): ");
            float ramLoad = Convert.ToSingle(Console.ReadLine());

            Console.Write("Пинг (мс): ");
            int ping = Convert.ToInt32(Console.ReadLine());

            Console.Write("Часов аптайма: ");
            int uptime = Convert.ToInt32(Console.ReadLine());

            Console.Write("Сервер запущен? (true/false): ");
            bool isOnline = Convert.ToBoolean(Console.ReadLine());

            // Вычисления
            double fillPercent = (double)onlinePlayers / maxCapacity * 100;
            int freeSlots = maxCapacity - onlinePlayers;
            bool isHealthy = isOnline && cpuLoad < 80 && ramLoad < 90 && ping < 100;

            // Вывод
            Console.WriteLine();
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("|      СОСТОЯНИЕ СЕРВЕРА          |");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine($"| Название:      {serverName}");
            Console.WriteLine($"| Онлайн:        {onlinePlayers} / {maxCapacity}");
            Console.WriteLine($"| Заполненность: {fillPercent:F1}%");
            Console.WriteLine($"| Свободно:      {freeSlots} слотов");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine($"| CPU:           {cpuLoad}%");
            Console.WriteLine($"| RAM:           {ramLoad}%");
            Console.WriteLine($"| Пинг:          {ping} мс");
            Console.WriteLine($"| Аптайм:        {uptime} ч");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine($"| Статус:        {(isOnline ? "ОНЛАЙН" : "ОФЛАЙН")}");
            Console.WriteLine($"| Здоровье:      {(isHealthy ? "НОРМА" : "ВНИМАНИЕ")}");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine($"| Проверено:     {DateTime.Now:dd.MM.yyyy HH:mm}");
            Console.WriteLine("+----------------------------------+");
        }
    }
}