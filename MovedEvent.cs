using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class MovedEvent : IJournalEntry
    {
        public string FromShelf { get; }
        public int FromSlot { get; }
        public string ToShelf { get; }
        public int ToSlot { get; }
        public string Item { get; }

        public MovedEvent(string fromShelf, int fromSlot, string toShelf, int toSlot, string item)
        {
            FromShelf = fromShelf;
            FromSlot = fromSlot;
            ToShelf = toShelf;
            ToSlot = toSlot;
            Item = item;
        }

        public string ToLogLine() => $"{FromShelf}|{FromSlot}|{ToShelf}|{ToSlot}|{Item}";
        public string ToScreenLine() => $"Пренос | с {FromShelf}:{FromSlot} на {ToShelf}:{ToSlot} | товар «{Item}»";

        public static MovedEvent FromLogLine(string line)
        {
            string[] p = line.Split('|');
            return new MovedEvent(p[0], int.Parse(p[1]), p[2], int.Parse(p[3]), p[4]);
        }
    }

}
