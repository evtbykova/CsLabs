namespace sem_1_lab_02_server_config
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("<<<Запуск настройки сервера....>>>");

            // количество игроков
            Console.WriteLine("- Сколько игроков онлайн?");
            if (!int.TryParse(Console.ReadLine(), out int players))
            {
                Console.WriteLine("<<Неверный ввод>>");
                return;
            }

            // оперативная память
            Console.WriteLine("- Сколько оперативной памяти доступно (ГБ)?");
            if (!int.TryParse(Console.ReadLine(), out int memory))
            {
                Console.WriteLine("<<Неверный ввод>>");
                return;
            }

            // система защиты (SPS)
            Console.WriteLine("- Включить 'Систему защиты' (SPS)? Y/N (или Д/Н)");
            string spsInput = Console.ReadLine().ToUpper();
            if (spsInput != "Y" && spsInput != "N" && spsInput != "Д" && spsInput != "Н")
            {
                Console.WriteLine("<<Неверный ввод>>");
                return;
            }
            bool spsOn = (spsInput == "Y" || spsInput == "Д");

            // публичный или приватный сервер
            Console.WriteLine("- Сервер публичный? Y/N (или Д/Н)");
            string serverInput = Console.ReadLine().ToUpper();
            if (serverInput != "Y" && serverInput != "N" && serverInput != "Д" && serverInput != "Н")
            {
                Console.WriteLine("<<Неверный ввод>>");
                return;
            }
            bool isPublic = (serverInput == "Y" || serverInput == "Д");

            // проверка бана
            Console.WriteLine("- Вы забанены на этом сервере? Y/N (или Д/Н)");
            string banInput = Console.ReadLine().ToUpper();
            if (banInput != "Y" && banInput != "N" && banInput != "Д" && banInput != "Н")
            {
                Console.WriteLine("<<Неверный ввод>>");
                return;
            }
            bool isBanned = (banInput == "Y" || banInput == "Д");

            // вывод результата
            Console.WriteLine(CheckConfiguration(players, memory, spsOn, isPublic, isBanned));
        }

        public static string CheckConfiguration(
            int players, int memory, bool spsOn, bool isPublic, bool isBanned)
        {
            // запуск невозможен
            if (players <= 0)
                return "Запуск невозможен: количество игроков должно быть больше нуля.";

            if (players > 50)
                return "Запуск невозможен: превышено максимальное количество игроков (50).";

            if (memory < 4)
                return "Запуск невозможен: серверу недостаточно оперативной памяти.";

            if (!isPublic)
                return "Запуск невозможен: сервер настроен как приватный, доступ запрещён.";

            if (isBanned)
                return "Запуск невозможен: вы забанены на этом сервере.";

            // запуск возможен с предупреждением
            if (!spsOn)
                return "Запуск возможен с предупреждением: 'Security Protection System' отключена.";

            // всё в порядке
            return "Сервер готов к запуску.";
        }
    }
}