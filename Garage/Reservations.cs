using Registry;
using System;
using System.Collections.Generic;
using System.Text;

namespace Garage
{
    internal record struct Reservation(Int64 Ticks, string Space);
    internal class Reservations(IRegistry ir)
    {
        internal SortedList<Reservation, int> Book { get; private set; } = new();

        public string Filename { get; set; } = Path.Join([
            ir.GetDataRoot(), "Application", "Book.json"]);

        internal void LoadIfPossible()
        {
            var book = Book;
            try { Book = MustLoad(); }
            catch { Book = book; }
        }

        internal SortedList<Reservation, int> MustLoad()
        {
            string? text = System.IO.File.ReadAllText(Filename);
            if (string.IsNullOrEmpty(text)) return new();
            var book = System.Text.Json.JsonSerializer
                .Deserialize<SortedList<Reservation, int>>(text!);
            if (book == null) return new();
            return book!;
        }
        internal string Json()
        {
            return System.Text.Json.JsonSerializer
                .Serialize<SortedList<Reservation, int>>(Book);
        }
        internal void Save()
        {
            System.IO.File.WriteAllText(Filename, Json());
        }
        IEnumerable<Reservation> Range(Int64 start, Int64 end)
        {
            int low = Book.BinarySearch(new Reservation(start, ""));
        }
    }
}