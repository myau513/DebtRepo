using Domain;
using System.Data.SqlClient; // System.Data, не Microsoft!
using Dapper;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer
{
    public class DapperRepository : IRepository<Debt>
    {
        private readonly string _connectionString;

        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Debt entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
                    INSERT INTO Debts (Subject, Description, DueDate, Status, CreatedDate) 
                    OUTPUT INSERTED.Id
                    VALUES (@Subject, @Description, @DueDate, @Status, @CreatedDate)";

                entity.Id = connection.ExecuteScalar<int>(query, entity);
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "DELETE FROM Debts WHERE Id = @Id";
                connection.Execute(query, new { Id = id });
            }
        }

        public IEnumerable<Debt> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Debt>(
                    "SELECT * FROM Debts ORDER BY DueDate");
            }
        }

        public Debt GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<Debt>(
                    "SELECT * FROM Debts WHERE Id = @Id",
                    new { Id = id });
            }
        }

        public void Update(Debt entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"
                    UPDATE Debts SET 
                    Subject = @Subject, 
                    Description = @Description, 
                    DueDate = @DueDate, 
                    Status = @Status, 
                    CreatedDate = @CreatedDate 
                    WHERE Id = @Id";

                connection.Execute(query, entity);
            }
        }
    }
}