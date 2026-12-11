using System;
using System.IO;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");

        bool eventStarted = false;
        DateTime eventDate = DateTime.MinValue;
        string eventName = "";
        int warningsCount = 0;
        int errorsCount = 0;
        string winnerClan = "";
        int winnerPoints = 0;
        string lootItem = "";
        string consolationClan = "";
        int consolationPoints = 0;
        string bestPlayer = "";
        int maxKills = -1;

        foreach (string line in lines)
        {
            // Начало события
            if (line.Contains("[Event] Событие началось:"))
            {
                eventStarted = true;
                eventDate = DateTime.Parse(line.Substring(0, 19));
                int nameStart = line.IndexOf("Событие началось: ") + 19; // +19 - длина фразы
                eventName = line.Substring(nameStart).Trim(); // Добавил Trim
            }

            // Конец события
            if (eventStarted && line.Contains($"Событие \"{eventName}\" закрыто"))
            {
                break;
            }

            if (!eventStarted) continue;

            // Ошибки и предупреждения
            if (line.Contains("[Warning]")) warningsCount++;
            if (line.Contains("[Error]")) errorsCount++;

            // Лучший игрок (твой рабочий код)
            if (line.Contains("[Statistics] Игрок "))
            {
                int nameStart = line.IndexOf("Игрок ") + 6;
                int nameEnd = line.IndexOf(" победил ", nameStart);
                string playerName = line.Substring(nameStart, nameEnd - nameStart);

                int winsStart = line.IndexOf("победил ") + 8;
                int winsEnd = line.IndexOf(" врагов", winsStart);
                int kills = int.Parse(line.Substring(winsStart, winsEnd - winsStart));

                if (kills > maxKills)
                {
                    maxKills = kills;
                    bestPlayer = playerName;
                }
            }

            // Ищем КЛАН-ПОБЕДИТЕЛЯ (по ключевым словам из условия)
            if (line.Contains(" объявлены победителями события"))
            {
                // Берем текст после последнего ] (тега лога) и до слова " объявлены"
                int clanStart = line.LastIndexOf("] ") + 2;
                int clanEnd = line.IndexOf(" объявлены победителями");
                winnerClan = line.Substring(clanStart, clanEnd - clanStart).Trim();
            }

            // Ищем ОЧКИ победителя (только если клан уже найден)
            if (!string.IsNullOrEmpty(winnerClan) && line.Contains(winnerClan + " получили") && line.Contains("очков события"))
            {
                int ptsStart = line.IndexOf("получили ") + 9; // 9 - длина слова "получили "
                int ptsEnd = line.IndexOf(" очков", ptsStart);
                winnerPoints = int.Parse(line.Substring(ptsStart, ptsEnd - ptsStart).Trim());
            }

            // Ивентовый предмет
            if (line.Contains("получили ивентовый предмет:"))
            {
                int start = line.IndexOf("получили ивентовый предмет:") + 27;
                lootItem = line.Substring(start).Trim(); // Trim убирает лишние пробелы
            }

            // Утешительная награда
            if (line.Contains("получили утешительную награду:"))
            {
                // Извлекаем клан
                int clanStart = line.LastIndexOf("] ") + 2;
                int clanEnd = line.IndexOf(" получили утешительную награду:");
                consolationClan = line.Substring(clanStart, clanEnd - clanStart).Trim();

                // Извлекаем очки
                int ptsStart = line.IndexOf("награду:") + 8;
                int ptsEnd = line.IndexOf(" очков", ptsStart);
                consolationPoints = int.Parse(line.Substring(ptsStart, ptsEnd - ptsStart).Trim());
            }
        }

        // Вывод результата
        Console.WriteLine("# Итоги события: {0}", eventName);
        Console.WriteLine("Дата: {0:dd.MM.yyyy}", eventDate);
        Console.WriteLine("Победитель: {0}", winnerClan);
        Console.WriteLine("Очки победителя: {0}", winnerPoints);
        Console.WriteLine("Ивентовый предмет: {0}", lootItem);
        Console.WriteLine("Утешительная награда {0}: {1} очков", consolationClan, consolationPoints);
        Console.WriteLine("Предупреждений во время события: {0}", warningsCount);
        Console.WriteLine("Ошибок во время события: {0}", errorsCount);
        Console.WriteLine("Лучший игрок: {0} ({1} побед)", bestPlayer, maxKills);

        Console.WriteLine();
        Console.WriteLine("Нажми Enter...");
        Console.ReadLine();
    }
}