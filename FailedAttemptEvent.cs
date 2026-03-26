using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class FailedAttemptEvent : IJournalEntry
    {
        public string Operation { get; }
        public string ShelfInfo { get; }
        public string Reason { get; }
        public FailedAttemptEvent(string operation, string shelfInfo, string reason)
        {
            Operation = operation;
            ShelfInfo = shelfInfo;
            Reason = reason;
        }

        public string ToLogLine() => $"{Operation}|{ShelfInfo}|{Reason}";
        public string ToScreenLine() => $"Неудача | {Operation} | {ShelfInfo} | причина: {Reason}";

        public static FailedAttemptEvent FromLogLine(string line)
        {
            string[] p = line.Split(new char[] { '|' }, 3);
            return new FailedAttemptEvent(p[0], p[1], p[2]);
        }
    }
}
