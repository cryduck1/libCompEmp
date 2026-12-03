using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("\n========================================");
        Console.WriteLine($"   {title}");
        Console.WriteLine("========================================\n");
    }

    public static void PrintSeparator() => Console.WriteLine("----------------------------------------");

    public static void PrintMessage(string message) => Console.WriteLine($"\n[INFO] {message}\n");

    public static void PrintError(string message) => Console.WriteLine($"\n[ERROR] {message}\n");

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
        foreach (var emp in company.Employees)
        {
            Console.WriteLine($"  [Emp.ID: {emp.Id}] {emp.Name} → Компания: [{emp.Company?.Name ?? "Удалена"}]");
        }
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        Console.WriteLine($"[ID: {employee.Id}] {employee.Name} | CompanyId: {employee.CompanyId} | Company: {employee.Company?.Name ?? "Нет связи"}");
    }
}