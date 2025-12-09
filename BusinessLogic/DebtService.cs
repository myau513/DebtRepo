using Domain;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogic
{
    public class DebtService
    {
        private readonly IRepository<Debt> _repository;

        public DebtService(IRepository<Debt> repository)
        {
            _repository = repository;
        }

        public List<Debt> GetDebtsSortedByDueDate()
        {
            return _repository.GetAll()
                .OrderBy(d => d.DueDate)
                .ToList();
        }

        public void UpdateDebtStatus(int debtId, DebtStatus newStatus)
        {
            var debt = _repository.GetById(debtId);
            if (debt == null)
                throw new ArgumentException($"Долг с ID {debtId} не найден");

            if (newStatus == DebtStatus.Completed && debt.Status == DebtStatus.NotStarted)
                throw new InvalidOperationException("Нельзя завершить не начатый долг!");

            debt.Status = newStatus;
            _repository.Update(debt);
        }

        public void AddDebt(string subject, string description, DateTime dueDate)
        {
            var debt = new Debt
            {
                Subject = subject,
                Description = description,
                DueDate = dueDate,
                Status = DebtStatus.NotStarted,
                CreatedDate = DateTime.Now
            };

            _repository.Add(debt);
        }

        public void RemoveDebt(int id)
        {
            _repository.Delete(id);
        }

        public List<Debt> GetDebtsByStatus(DebtStatus status)
        {
            return _repository.GetAll()
                .Where(d => d.Status == status)
                .OrderBy(d => d.DueDate)
                .ToList();
        }
    }
}