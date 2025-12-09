using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer
{
    public class EntityRepository : IRepository<Debt>
    {
        private readonly DebtContext _context;

        public EntityRepository(string connectionString)
        {
            _context = new DebtContext(connectionString);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        public void Add(Debt entity)
        {
            _context.Debts.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Debts.Find(id);
            if (entity != null)
            {
                _context.Debts.Remove(entity);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Debt> GetAll()
        {
            return _context.Debts
                .AsNoTracking()
                .OrderBy(d => d.DueDate)
                .ToList();
        }

        public Debt GetById(int id)
        {
            return _context.Debts.Find(id);
        }

        public void Update(Debt entity)
        {
            _context.Debts.Update(entity);
            _context.SaveChanges();
        }
    }
}