using BusinessLogic;
using DataAccessLayer;
using Domain;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Система управления учебными долгами ===");
        Console.WriteLine("Выберите технологию работы с БД:");
        Console.WriteLine("1 - Entity Framework Core");
        Console.WriteLine("2 - Dapper");
        Console.Write("Ваш выбор: ");

        var choice = Console.ReadLine();

        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=DebtDb;Trusted_Connection=True;TrustServerCertificate=True;";

        IRepository<Debt> repository;
        if (choice == "1")
        {
            Console.WriteLine("Используется Entity Framework Core");
            repository = new EntityRepository(connectionString);
        }
        else
        {
            Console.WriteLine("Используется Dapper");
            repository = new DapperRepository(connectionString);
        }

        var debtService = new DebtService(repository);

        // Главное меню
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n=== Меню ===");
            Console.WriteLine("1. Добавить долг");
            Console.WriteLine("2. Показать все долги (отсортированные по сроку)");
            Console.WriteLine("3. Изменить статус долга");
            Console.WriteLine("4. Показать долги по статусу");
            Console.WriteLine("5. Удалить долг");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            var action = Console.ReadLine();

            switch (action)
            {
                case "1":
                    AddDebt(debtService);
                    break;

                case "2":
                    ShowAllDebts(debtService);
                    break;

                case "3":
                    ChangeDebtStatus(debtService);
                    break;

                case "4":
                    ShowDebtsByStatus(debtService);
                    break;

                case "5":
                    DeleteDebt(debtService);
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }

        Console.WriteLine("Программа завершена.");
    }

    static void AddDebt(DebtService service)
    {
        try
        {
            Console.Write("Предмет: ");
            var subject = Console.ReadLine();

            Console.Write("Описание: ");
            var description = Console.ReadLine();

            Console.Write("Срок сдачи (дд.мм.гггг): ");
            if (DateTime.TryParse(Console.ReadLine(), out var dueDate))
            {
                service.AddDebt(subject, description, dueDate);
                Console.WriteLine("✅ Долг добавлен!");
            }
            else
            {
                Console.WriteLine("❌ Неверный формат даты!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }

    static void ShowAllDebts(DebtService service)
    {
        var debts = service.GetDebtsSortedByDueDate();

        Console.WriteLine("\n=== Все долги (отсортированные по сроку) ===");
        if (!debts.Any())
        {
            Console.WriteLine("Долгов нет.");
            return;
        }

        foreach (var debt in debts)
        {
            Console.WriteLine($"ID: {debt.Id} | {debt.Subject} | До: {debt.DueDate:dd.MM.yyyy} | Статус: {debt.Status}");
        }
    }

    static void ChangeDebtStatus(DebtService service)
    {
        try
        {
            Console.Write("ID долга: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("❌ Неверный ID!");
                return;
            }

            Console.WriteLine("Выберите новый статус:");
            Console.WriteLine("0 - Не начат");
            Console.WriteLine("1 - В процессе");
            Console.WriteLine("2 - Выполнен");
            Console.Write("Статус: ");

            if (Enum.TryParse<DebtStatus>(Console.ReadLine(), out var status))
            {
                service.UpdateDebtStatus(id, status);
                Console.WriteLine("✅ Статус обновлён!");
            }
            else
            {
                Console.WriteLine("❌ Неверный статус!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }

    static void ShowDebtsByStatus(DebtService service)
    {
        Console.WriteLine("Выберите статус:");
        Console.WriteLine("0 - Не начат");
        Console.WriteLine("1 - В процессе");
        Console.WriteLine("2 - Выполнен");
        Console.Write("Статус: ");

        if (Enum.TryParse<DebtStatus>(Console.ReadLine(), out var status))
        {
            var debts = service.GetDebtsByStatus(status);

            Console.WriteLine($"\n=== Долги со статусом '{status}' ===");
            if (!debts.Any())
            {
                Console.WriteLine("Долгов с таким статусом нет.");
                return;
            }

            foreach (var debt in debts)
            {
                Console.WriteLine($"ID: {debt.Id} | {debt.Subject} | До: {debt.DueDate:dd.MM.yyyy}");
            }
        }
        else
        {
            Console.WriteLine("❌ Неверный статус!");
        }
    }

    static void DeleteDebt(DebtService service)
    {
        Console.Write("ID долга для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("❌ Неверный ID!");
            return;
        }

        try
        {
            service.RemoveDebt(id);
            Console.WriteLine("✅ Долг удалён!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }
}