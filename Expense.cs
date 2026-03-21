using System;

namespace ExpenseTracker
{
    internal class Expense
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Amount { get; set; }
        public DateTime Created { get; set; }  = DateTime.Now;

        public Expense (int id, string name, string description, int amount, DateTime created)
        {
            Id = id;
            Name = name;
            Description = description;
            Amount = amount;
            Created = created;
        }
    }
}
