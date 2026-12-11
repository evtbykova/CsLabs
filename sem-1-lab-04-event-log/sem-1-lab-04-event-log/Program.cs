using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace sem_1_lab_04_event_log
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Читаем файл
            string[] lines = File.ReadAllLines("event_server.log");

            // Преобразуем строки в объекты
            LogEntry[] entries = ParseLog(lines);

            // Выводим информацию для проверки
            Console.WriteLine($"Всего записей: {entries.Length}");
            if (entries.Length > 0)
            {
                Console.WriteLine($"Первая: {entries[0].Timestamp:yyyy-MM-dd HH:mm:ss.fff} | {entries[0].Level} | {entries[0].Category} | {entries[0].Message}");
            }
            Console.WriteLine();

            // Проверяем статус сервера и считаем ошибки
            Console.WriteLine("Статус сервера: " + GetServerStatus(entries));
            Console.WriteLine("Fatal записей: " + CountByLevel(entries, "Fatal"));
            Console.WriteLine("Error записей: " + CountByLevel(entries, "Error"));

            Console.WriteLine("\nНажми любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Парсит массив строк в массив записей
        public static LogEntry[] ParseLog(string[] lines)
        {
            var list = new List<LogEntry>();
            foreach (var line in lines)
            {
                // Пропускаем пустые строки
                if (string.IsNullOrWhiteSpace(line)) continue;
                list.Add(ParseLine(line));
            }
            return list.ToArray();
        }

        // Парсит одну строку лога в объект
        public static LogEntry ParseLine(string line)
        {
            // Извлекаем дату из первых 23 символов
            string timeStr = line.Substring(0, 23);
            DateTime timestamp = DateTime.ParseExact(
                timeStr, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);

            // Ищем индексы квадратных скобок
            int firstOpen = line.IndexOf('[');
            int firstClose = line.IndexOf(']', firstOpen);
            int secondOpen = line.IndexOf('[', firstClose);
            int secondClose = line.IndexOf(']', secondOpen);

            return new LogEntry
            {
                Timestamp = timestamp,
                Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1),
                Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1),
                // Берем всё, что идет после второй скобки
                Message = line.Substring(secondClose + 2).Trim()
            };
        }

        // Фильтрует записи по дате
        public static List<LogEntry> FilterByDate(LogEntry[] entries, DateTime date)
        {
            var result = new List<LogEntry>();
            foreach (var e in entries)
                if (e.Timestamp.Date == date.Date) result.Add(e);
            return result;
        }

        // Фильтрует записи по уровню
        public static List<LogEntry> FilterByLevel(LogEntry[] entries, string level)
        {
            var result = new List<LogEntry>();
            foreach (var e in entries)
                if (e.Level == level) result.Add(e);
            return result;
        }

        // Фильтрует записи по категории
        public static List<LogEntry> FilterByCategory(LogEntry[] entries, string category)
        {
            var result = new List<LogEntry>();
            foreach (var e in entries)
                if (e.Category == category) result.Add(e);
            return result;
        }

        // Ищет текст в сообщениях без учета регистра
        public static List<LogEntry> Search(LogEntry[] entries, string text)
        {
            var result = new List<LogEntry>();
            foreach (var e in entries)
                if (e.Message.Contains(text, StringComparison.OrdinalIgnoreCase)) result.Add(e);
            return result;
        }

        // Считает количество записей определенного уровня
        public static int CountByLevel(LogEntry[] entries, string level)
        {
            return FilterByLevel(entries, level).Count;
        }

        // Определяет статус сервера
        public static string GetServerStatus(LogEntry[] entries)
        {
            string criticalMessage = null;
            bool hasError = false;

            foreach (var e in entries)
            {
                // Ищем фатальную ошибку на сервере
                if (e.Level == "Fatal" && e.Category == "Server" && criticalMessage == null)
                    criticalMessage = e.Message;

                // Проверяем наличие любых ошибок
                if (e.Level == "Error")
                    hasError = true;
            }

            // Если есть фатальная ошибка, возвращаем её текст
            if (criticalMessage != null)
                return "КРИТИЧЕСКАЯ ОШИБКА: " + criticalMessage;

            // Если есть просто ошибки
            if (hasError)
                return "Есть ошибки: требуется проверка";

            // Если всё хорошо
            return "Сервер работает штатно";
        }
    }
}