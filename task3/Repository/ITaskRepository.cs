using System.Collections.Generic;

namespace task3.Repository
{
    internal interface ITaskRepository
    {
        void Add(Task task);
        List<Task> CheckTasks();
        Task GetById(int id);
        void UpdateTaskStatus(int id, bool isCompleted);
        void Delete(int id);
    }
}
