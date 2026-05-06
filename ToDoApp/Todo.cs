using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsSuccess { get; set; }
        public string ToFileString() {
            return $"{Id}|{IsSuccess}|{Title}";
        }
        public override string ToString()
        {
            return $"[{(IsSuccess ? "x" : "")}] {Id}:{Title}";
        }
        public Todo FromFileString(string line) {
            var parts = line.Split('|');
            return new Todo
            {
                Id = int.Parse(parts[0]),
                IsSuccess = bool.Parse(parts[1]),
                Title = parts[2]
            };
        }
    }
}
