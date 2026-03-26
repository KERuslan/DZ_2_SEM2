using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DZ_2
{
    public class Shelf
    {
        private readonly string[] _slots;
        public int Size => _slots.Length;

        public Shelf(int size)
        {
            _slots = new string[size];
        }
        private void CheckIndex(int index)
        {
            if (index < 0 || index >= _slots.Length)
                throw new System.IndexOutOfRangeException($"Слот {index + 1} выходит за пределы полки");
        }

        public bool IsEmpty(int index)
        {
            CheckIndex(index);
            return _slots[index] == null;
        }

        public bool Place(int index, string item)
        {
            CheckIndex(index);
            if (_slots[index] != null) return false;
            _slots[index] = item;
            return true;
        }
        public string Take(int index)
        {
            CheckIndex(index);
            string item = _slots[index];
            if (item == null) return null;
            _slots[index] = null;
            return item;
        }
        public string Read(int index)
        {
            CheckIndex(index);
            return _slots[index];
        }
        public string Display(string name)
        {
            var sb = new StringBuilder();
            sb.Append($"Полка {name}: ");
            for (int i = 0; i < _slots.Length; i++)
            {
                string content = _slots[i] ?? "пусто";
                sb.Append($"[{i + 1}] {content}  ");
            }
            return sb.ToString().TrimEnd();
        }
    }
}
