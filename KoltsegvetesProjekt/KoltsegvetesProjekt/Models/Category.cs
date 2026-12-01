using System;
using System.Collections.Generic;
using System.Text;

namespace KoltsegvetesProjekt.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Opcionális, de a felületen és diagramokon nagyon jól mutat:
        public string ColorHex { get; set; } = "#3B82F6";

        // Navigációs tulajdonság (1-N kapcsolat az EF Core / LINQ miatt):
        public List<Expense> Expenses { get; set; } = new();
    }
}
