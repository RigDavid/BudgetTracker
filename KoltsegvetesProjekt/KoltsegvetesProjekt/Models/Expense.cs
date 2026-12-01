using System;
using System.Collections.Generic;
using System.Text;

namespace KoltsegvetesProjekt.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string? Note { get; set; }

        // Saját domain-logikához (ismétlődő havi kiadások felismerése):
        public bool IsRecurring { get; set; }

        // Kapcsolat a Category entitáshoz (1-N):
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
