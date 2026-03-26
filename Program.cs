using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    internal class Program
    {
        const int S = 3;

        const string PlacedFile = "placed.log";
        const string TakenFile = "taken.log";
        const string MovedFile = "moved.log";
        const string FailedFile = "failed.log";

        static Journal<PlacedEvent> placedJournal = new Journal<PlacedEvent>();
        static Journal<TakenEvent> takenJournal = new Journal<TakenEvent>();
        static Journal<MovedEvent> movedJournal = new Journal<MovedEvent>();
        static Journal<FailedAttemptEvent> failedJournal = new Journal<FailedAttemptEvent>();

        static Shelf shelfA = new Shelf(S);
        static Shelf shelfB = new Shelf(S);
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Склад");

            LoadJournals();
            Console.WriteLine("Журналы загружены из файлов");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine(shelfA.Display("A"));
                Console.WriteLine(shelfB.Display("B"));
                Console.WriteLine("1 - Положить товар");
                Console.WriteLine("2 - Забрать товар");
                Console.WriteLine("3 - Перенести товар");
                Console.WriteLine("4 - Показать журналы");
                Console.WriteLine("5 - Выход");
                Console.Write("Ваш выбор:");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine($"Введите число от 1 до 3.");
                    continue;
                }

                switch (choice)
                {
                    case 1: DoPlace(); break;
                    case 2: DoTake(); break;
                    case 3: DoMove(); break;
                    case 4: ShowJournals(); break;
                    case 5:
                        SaveJournals();
                        return;
                    default:
                        Console.WriteLine("Неверный пункт меню. Повторите ввод.");
                        break;
                }
            }
        }
        static void DoPlace()
        {
            if (!ReadShelf(out Shelf shelf, out string shelfName)) return;
            if (!ReadSlot(out int slot)) return;

            Console.Write("Название товара: ");
            string item = Console.ReadLine();

            int idx = slot - 1;
            if (!shelf.Place(idx, item))
            {
                Console.WriteLine("Нельзя положить: слот уже занят.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Положить",
                    $"полка {shelfName} слот {slot}",
                    "слот занят"));
                return;
            }

            placedJournal.Add(new PlacedEvent(shelfName, slot, item));
            Console.WriteLine("Операция выполнена.");
        }
        static void DoTake()
        {
            if (!ReadShelf(out Shelf shelf, out string shelfName)) return;
            if (!ReadSlot(out int slot)) return;

            int idx = slot - 1;
            string item = shelf.Take(idx);
            if (item == null)
            {
                Console.WriteLine("Нельзя забрать: слот пуст.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Забрать",
                    $"полка {shelfName} слот {slot}",
                    "слот пуст"));
                return;
            }

            takenJournal.Add(new TakenEvent(shelfName, slot, item));
            Console.WriteLine($"Забран товар: {item}");
        }

        static void DoMove()
        {
            Console.Write("Полка-источник (A или B): ");
            if (!ParseShelf(Console.ReadLine(), out Shelf fromShelf, out string fromName))
            {
                Console.WriteLine("Неверное имя полки. Введите A или B.");
                return;
            }
            if (!ReadSlot(out int fromSlot, "Слот-источник")) return;

            Console.Write("Полка-назначение (A или B): ");
            if (!ParseShelf(Console.ReadLine(), out Shelf toShelf, out string toName))
            {
                Console.WriteLine("Неверное имя полки. Введите A или B.");
                return;
            }
            if (!ReadSlot(out int toSlot, "Слот-назначение")) return;

            int fromIdx = fromSlot - 1;
            int toIdx = toSlot - 1;

            string itemToMove = fromShelf.Read(fromIdx);
            if (itemToMove == null)
            {
                Console.WriteLine("Нельзя перенести: слот-источник пуст.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    $"полка {fromName} слот {fromSlot}",
                    "слот пуст"));
                return;
            }
            if (!toShelf.IsEmpty(toIdx))
            {
                Console.WriteLine("Нельзя перенести: слот-назначение занят.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    $"полка {toName} слот {toSlot}",
                    "слот назначения занят"));
                return;
            }

            fromShelf.Take(fromIdx);
            toShelf.Place(toIdx, itemToMove);

            movedJournal.Add(new MovedEvent(fromName, fromSlot, toName, toSlot, itemToMove));
            Console.WriteLine("Операция выполнена.");
        }

        static void ShowJournals()
        {
            Console.WriteLine();
            Console.WriteLine("Размещения");
            foreach (var e in placedJournal.GetAll())
                Console.WriteLine(e.ToScreenLine());

            Console.WriteLine("Изъятия");
            foreach (var e in takenJournal.GetAll())
                Console.WriteLine(e.ToScreenLine());

            Console.WriteLine("Переносы");
            foreach (var e in movedJournal.GetAll())
                Console.WriteLine(e.ToScreenLine());

            Console.WriteLine("Неуспешные попытки");
            foreach (var e in failedJournal.GetAll())
                Console.WriteLine(e.ToScreenLine());
        }
        static void SaveJournals()
        {
            Console.WriteLine($"Сохранение журналов в {PlacedFile}, {TakenFile}, {MovedFile}, {FailedFile}…");
            placedJournal.SaveToFile(PlacedFile);
            takenJournal.SaveToFile(TakenFile);
            movedJournal.SaveToFile(MovedFile);
            failedJournal.SaveToFile(FailedFile);
        }

        static void LoadJournals()
        {
            if (File.Exists(PlacedFile))
            {
                foreach (string line in File.ReadAllLines(PlacedFile, Encoding.UTF8))
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var ev = PlacedEvent.FromLogLine(line);
                        placedJournal.Add(ev);
                        GetShelf(ev.Shelf).Place(ev.Slot - 1, ev.Item);
                    }
            }

            if (File.Exists(TakenFile))
            {
                foreach (string line in File.ReadAllLines(TakenFile, Encoding.UTF8))
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var ev = TakenEvent.FromLogLine(line);
                        takenJournal.Add(ev);
                        GetShelf(ev.Shelf).Take(ev.Slot - 1);
                    }
            }

            if (File.Exists(MovedFile))
            {
                foreach (string line in File.ReadAllLines(MovedFile, Encoding.UTF8))
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var ev = MovedEvent.FromLogLine(line);
                        movedJournal.Add(ev);
                        string item = GetShelf(ev.FromShelf).Take(ev.FromSlot - 1);
                        if (item != null)
                            GetShelf(ev.ToShelf).Place(ev.ToSlot - 1, item);
                    }
            }

            if (File.Exists(FailedFile))
            {
                foreach (string line in File.ReadAllLines(FailedFile, Encoding.UTF8))
                    if (!string.IsNullOrWhiteSpace(line))
                        failedJournal.Add(FailedAttemptEvent.FromLogLine(line));
            }
        }
        static Shelf GetShelf(string name)
        {
            return name.ToUpper() == "A" ? shelfA : shelfB;
        }

        static bool ParseShelf(string input, out Shelf shelf, out string name)
        {
            input = (input ?? "").Trim().ToUpper();
            if (input == "A") { shelf = shelfA; name = "A"; return true; }
            if (input == "B") { shelf = shelfB; name = "B"; return true; }
            shelf = null; name = null; return false;
        }

        static bool ReadShelf(out Shelf shelf, out string name)
        {
            Console.Write("Полка (A или B): ");
            string input = Console.ReadLine();
            if (ParseShelf(input, out shelf, out name)) return true;
            Console.WriteLine("Неверное имя полки. Введите A или B.");
            shelf = null; name = null; return false;
        }

        static bool ReadSlot(out int slot, string prompt = "Номер слота")
        {
            while (true)
            {
                Console.Write($"{prompt} (1-{S}): ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out slot))
                {
                    Console.WriteLine($"Введите число от 1 до {S}.");
                    continue;
                }
                if (slot < 1 || slot > S)
                {
                    Console.WriteLine($"Слот должен быть от 1 до {S}.");
                    continue;
                }
                return true;
            }
        }
    }
}
