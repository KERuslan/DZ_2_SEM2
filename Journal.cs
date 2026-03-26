using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class Journal<T> where T : IJournalEntry
    {
        private readonly List<T> _entries = new List<T>();
        public void Add(T entry) => _entries.Add(entry);
        public IReadOnlyList<T> GetAll() => _entries.AsReadOnly();
        public void SaveToFile(string path)
        {
            var lines = new List<string>();
            foreach (T entry in _entries)
                lines.Add(entry.ToLogLine());

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}
