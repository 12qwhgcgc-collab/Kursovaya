using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SnakeGame
{
    public static class RecordManager
    {
        private static string FilePath = "records.txt";

        public static void AddRecord(string name, int score)
        {
            var records = GetRecords();
            records.Add((name, score));

            var sorted = records
                .OrderByDescending(r => r.score)
                .Take(10)
                .ToList();

            File.WriteAllLines(FilePath,
                sorted.Select(r => $"{r.name}:{r.score}"));
        }

        public static string GetRecordsText()
        {
            var records = GetRecords()
                .OrderByDescending(r => r.score)
                .Take(10)
                .ToList();

            if (records.Count == 0)
                return "Рекордов пока нет.";

            string result = "";
            int i = 1;

            foreach (var r in records)
            {
                result += $"{i}. {r.name} — {r.score}\n";
                i++;
            }

            return result;
        }

        private static List<(string name, int score)> GetRecords()
        {
            var list = new List<(string, int)>();

            if (!File.Exists(FilePath))
                return list;

            var lines = File.ReadAllLines(FilePath);

            foreach (var line in lines)
            {
                var parts = line.Split(':');
                if (parts.Length == 2 &&
                    int.TryParse(parts[1], out int score))
                {
                    list.Add((parts[0], score));
                }
            }

            return list;
        }
    }
}