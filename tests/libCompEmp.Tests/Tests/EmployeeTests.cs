using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private Repository CreateRepo(bool registerFactory = false)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        if (registerFactory)
        {
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
        }
        return repo;
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var repo = CreateRepo(false);
        var company = new Company("C", 1);
        
        var result = repo.AddEmployee("Ivan", company);
        
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_WorksCorrectly()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;

        var emp = repo.AddEmployee("Ivan", company);

        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp!.CompanyId);
        Assert.Same(company, emp.Company);
        Assert.Contains(emp, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_WorksCorrectly()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;

        var emp = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp!.CompanyId);
    }

    [Fact]
    public void AddEmployees_GeneratesSequentialIds()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;

        var e1 = repo.AddEmployee("A", company)!;
        var e2 = repo.AddEmployee("B", company)!;

        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsOnlyCompanyEmployees()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;
        repo.AddEmployee("A", company);
        repo.AddEmployee("B", company);

        var emps = repo.GetEmployees(company).ToList();

        Assert.Equal(2, emps.Count);
    }

    [Fact]
    public void GetEmployee_ByValidIds_Found()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;
        var emp = repo.AddEmployee("A", company)!;

        var found = repo.GetEmployee(emp.Id, company.Id);

        Assert.Same(emp, found);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_ByInvalidIds_ReturnsNull(int empId, int compId)
    {
        var repo = CreateRepo(true);
        var result = repo.GetEmployee(empId, compId);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;
        var emp = repo.AddEmployee("Old", company)!;
        emp.Name = "New";

        var updated = repo.UpdateEmployee(emp, company);

        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCollection()
    {
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Corp")!;
        var emp = repo.AddEmployee("A", company)!;

        repo.RemoveEmployee(emp, company);

        Assert.DoesNotContain(emp, company.Employees);
    }
}