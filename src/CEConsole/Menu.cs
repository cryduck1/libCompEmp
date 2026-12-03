using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход\n");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearAllData(); break;
                case 5: exit = true; break;
                default: ViewUtils.PrintError("Неверный выбор."); break;
            }
        }
        ViewUtils.PrintMessage("Приложение завершено.");
    }

    private void CompanyMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад\n");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddCompany(); break;
                case 2: ListCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: DeleteCompany(); break;
                case 5: back = true; break;
                default: ViewUtils.PrintError("Неверный выбор."); break;
            }
        }
    }

    private void EmployeeMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников компании");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад\n");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddEmployee(); break;
                case 2: ListEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: DeleteEmployee(); break;
                case 5: back = true; break;
                default: ViewUtils.PrintError("Неверный выбор."); break;
            }
        }
    }

    // --- CRUD Компаний ---
    private void AddCompany()
    {
        var name = ConsoleInput.ReadString("Введите название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            return;
        }

        var company = _repo.AddCompany(name);
        if (company is not null)
            ViewUtils.PrintMessage($"Компания '{company.Name}' создана (ID: {company.Id}).");
        else
            ViewUtils.PrintError("Ошибка создания компании.");
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компании отсутствуют.");
            return;
        }

        foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
        ViewUtils.PrintSeparator();
        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }

    private void UpdateCompany()
    {
        var id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var newName = ConsoleInput.ReadString($"Текущее имя: '{company.Name}'. Новое имя: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            return;
        }

        company.Name = newName;
        var updated = _repo.UpdateCompany(company);
        if (updated is not null)
            ViewUtils.PrintMessage($"Компания обновлена: '{updated.Name}'.");
        else
            ViewUtils.PrintError("Ошибка обновления.");
    }

    private void DeleteCompany()
    {
        var id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить компанию '{company.Name}' и всех её сотрудников? (y/n): "))
        {
            ViewUtils.PrintMessage("Удаление отменено.");
            return;
        }

        _repo.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания удалена.");
    }

    // --- CRUD Сотрудников ---
    private void AddEmployee()
    {
        var compId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(compId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания с таким ID не найдена.");
            return;
        }

        var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            return;
        }

        var emp = _repo.AddEmployee(name, company);
        if (emp is not null)
            ViewUtils.PrintMessage($"Сотрудник '{emp.Name}' добавлен (ID внутри компании: {emp.Id}).");
        else
            ViewUtils.PrintError("Ошибка добавления сотрудника.");
    }

    private void ListEmployees()
    {
        var compId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(compId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        ViewUtils.PrintHeader($"Сотрудники компании '{company.Name}'");
        var emps = _repo.GetEmployees(company).ToList();
        if (emps.Count == 0)
        {
            ViewUtils.PrintMessage("Сотрудники отсутствуют.");
        }
        else
        {
            foreach (var e in emps) ViewUtils.PrintEmployeeInfo(e);
        }
        
        ViewUtils.PrintSeparator();
        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }

    private void UpdateEmployee()
    {
        var compId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(compId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var emp = _repo.GetEmployee(empId, compId);
        if (emp is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        var newName = ConsoleInput.ReadString($"Текущее имя: '{emp.Name}'. Новое имя: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            return;
        }

        emp.Name = newName;
        var updated = _repo.UpdateEmployee(emp, company);
        if (updated is not null)
            ViewUtils.PrintMessage($"Сотрудник обновлен: '{updated.Name}'.");
        else
            ViewUtils.PrintError("Ошибка обновления.");
    }

    private void DeleteEmployee()
    {
        var compId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(compId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var emp = _repo.GetEmployee(empId, compId);
        if (emp is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить сотрудника '{emp.Name}'? (y/n): "))
        {
            ViewUtils.PrintMessage("Удаление отменено.");
            return;
        }

        _repo.RemoveEmployee(emp, company);
        ViewUtils.PrintMessage("Сотрудник удален.");
    }

    // --- Общие операции ---
    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}\n");

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данные отсутствуют.");
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
            return;
        }

        foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
        
        ViewUtils.PrintSeparator();
        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }

    private void ClearAllData()
    {
        if (!ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? Это действие необратимо! (y/n): "))
        {
            ViewUtils.PrintMessage("Очистка отменена.");
            return;
        }

        _repo.Context.Companies.Clear();
        ViewUtils.PrintMessage("Все данные очищены.");
    }
}