using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class PlacedEvent : IJournalEntry
    {
        public string Shelf { get; }
        public int Slot { get; }
        public string Item { get; }

        public PlacedEvent(string shelf, int slot, string item)
        {
            Shelf = shelf;
            Slot = slot;
            Item = item;
        }

        public string ToLogLine() => $"{Shelf}|{Slot}|{Item}";
        public string ToScreenLine() => $"Размещение | полка {Shelf} | слот {Slot} | товар «{Item}»";

        public static PlacedEvent FromLogLine(string line)
        {
            string[] p = line.Split('|');
            return new PlacedEvent(p[0], int.Parse(p[1]), p[2]);
        }
    }
}
