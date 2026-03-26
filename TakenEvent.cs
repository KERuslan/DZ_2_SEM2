using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class TakenEvent : IJournalEntry
    {
        public string Shelf { get; }
        public int Slot { get; }
        public string Item { get; }

        public TakenEvent(string shelf, int slot, string item)
        {
            Shelf = shelf;
            Slot = slot;
            Item = item;
        }
        public string ToLogLine() => $"{Shelf}|{Slot}|{Item}";
        public string ToScreenLine() => $"ИзЪятие | полка {Shelf} | слот {Slot} | товар «{Item}»";

        public static TakenEvent FromLogLine(string line)
        {
            string[] p = line.Split('|');
            return new TakenEvent(p[0], int.Parse(p[1]), p[2]);
        }
    }
}
