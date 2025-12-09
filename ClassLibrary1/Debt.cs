using System;

namespace Domain
{
    public class Debt : IDomainObject
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DebtStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public enum DebtStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2
    }
}