using System;
using System.Collections.Generic;
using System.Text;

namespace KoltsegvetesProjekt.Models
{
    public class MonthlyBudget
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal LimitAmount { get; set; }

        // Ha null, akkor az egész hónapra vonatkozó teljes keret; 
        // ha van értéke, akkor kategóriánként is tudsz keretet szabni:
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
