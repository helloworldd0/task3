using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using task3.Repository;

namespace task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = Environment.GetEnvironmentVariable("APP_CONNECTION")
                                          ?? ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;
                                         
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Open();
                Console.WriteLine("База данных подключена.");

                TaskRepository repository = new TaskRepository(db);

                while (true)
                {
                    Console.WriteLine("Выберите действие: ");
                    Console.WriteLine("1. Добавление новой задачи.");
                    Console.WriteLine("2. Просмотр всех задач.");
                    Console.WriteLine("3. Обновление состояния задачи.");
                    Console.WriteLine("4. Удаление задачи по id.");
                    Console.WriteLine("5. Завершить работу.");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Add(repository);
                            Console.WriteLine();
                            break;
                        case "2":
                            CheckTasks(repository);
                            Console.WriteLine();
                            break;
                        case "3":
                            UpdateTaskStatus(repository);
                            Console.WriteLine();
                            break;
                        case "4":
                            Delete(repository);
                            Console.WriteLine();
                            break;
                        case "5":
                            Console.WriteLine("Выход...");
                            return;
                        default:
                            Console.WriteLine("Неверный выбор, попробуйте снова.");
                            break;
                    }
                }
            }
        }

        private static void Add(TaskRepository repository)
        {
            Console.Write("Введите заголовок: ");
            string title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Заголовок обязателен.");
                return;
            }

            Console.Write("Описание (необязательно): ");
            string description = Console.ReadLine();

            Task item = new Task
            {
                Title = title,
                Description = description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            repository.Add(item);
            Console.WriteLine("Задача добавлена.");
        }

        private static void CheckTasks(TaskRepository repository)
        {
            List<Task> tasks = repository.CheckTasks();
            if (tasks == null || tasks.Count == 0)
            {
                Console.WriteLine("Задач не найдено.");
                return;
            }

            Console.WriteLine("Список задач:");
            foreach (Task t in tasks)
            {
                Console.WriteLine("Id:       " + t.Id);
                Console.WriteLine("Название: " + (t.Title ?? string.Empty));
                Console.WriteLine("Описание: " + (t.Description ?? string.Empty));
                Console.WriteLine("Статус:   " + (t.IsCompleted ? "Выполнено" : "В процессе"));
                Console.WriteLine("Создана:  " + t.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                Console.WriteLine(new string('-', 40));
            }
        }

        private static void UpdateTaskStatus(TaskRepository repository)
        {
            Console.Write("Id задачи для переключения статуса: ");
            string s = Console.ReadLine();
            if (!int.TryParse(s, out int id))
            {
                Console.WriteLine("Неверный id.");
                return;
            }

            try
            {
                Task task = repository.GetById(id);
                if (task == null)
                {
                    Console.WriteLine("Задача с таким id не найдена.");
                    return;
                }

                bool newStatus = !task.IsCompleted;
                repository.UpdateTaskStatus(id, newStatus);
                Console.WriteLine($"Статус задачи {id} обновлён на {(newStatus ? "Выполнено" : "В процессе")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при обновлении: " + ex.Message);
            }
        }

        private static void Delete(TaskRepository repository)
        {
            Console.Write("Id задачи для удаления: ");
            string s = Console.ReadLine();
            if (!int.TryParse(s, out int id))
            {
                Console.WriteLine("Неверный id.");
                return;
            }

            try
            {
                repository.Delete(id);
                Console.WriteLine($"Удаление задачи {id}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при удалении: " + ex.Message);
            }
        }
    }
 
}
