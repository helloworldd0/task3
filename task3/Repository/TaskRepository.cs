using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace task3.Repository
{
    internal class TaskRepository: ITaskRepository
    {
        private readonly IDbConnection _db;

        public TaskRepository(IDbConnection db) => _db = db;

        public void Add(Task task)
        {
            const string sql = @"
            INSERT INTO dbo.Tasks (Title, Description, IsCompleted, CreatedAt)
            VALUES (@Title, @Description, @IsCompleted, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() AS int);";
            _db.ExecuteScalar<int>(sql, new { task.Title, task.Description, task.IsCompleted, task.CreatedAt });
        }

        public List<Task> CheckTasks()
        {
            const string sql = "SELECT Id, Title, Description, IsCompleted, CreatedAt FROM dbo.Tasks;";
            return _db.Query<Task>(sql).ToList();
        }

        public Task GetById(int id)
        {
            const string sql = "SELECT Id, Title, Description, IsCompleted, CreatedAt FROM dbo.Tasks WHERE Id = @Id;";
            return _db.QueryFirstOrDefault<Task>(sql, new { Id = id });
        }

        public void UpdateTaskStatus(int id, bool isCompleted)
        {
            const string sql = "UPDATE dbo.Tasks SET IsCompleted = @IsCompleted WHERE Id = @Id;";
            _db.Execute(sql, new { Id = id, IsCompleted = isCompleted });
        }

        public void Delete(int id)
        {
            const string sql = "DELETE FROM dbo.Tasks WHERE Id = @Id;";
            _db.Execute(sql, new { Id = id });
        }
    }
}
