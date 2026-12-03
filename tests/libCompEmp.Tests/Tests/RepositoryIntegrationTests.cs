using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullLifecycle_CompaniesAndEmployeesWorkTogether()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var c1 = repo.AddCompany("Tech")!;
        var c2 = repo.AddCompany("Soft")!;
        var e1 = repo.AddEmployee("Alice", c1)!;
        var e2 = repo.AddEmployee("Bob", c2)!;

        // Assert
        Assert.Equal(2, repo.Context.Companies.Count);
        Assert.Same(c1, e1.Company);
        Assert.Same(c2, e2.Company);
        Assert.NotNull(repo.GetCompany(c1.Id));
        Assert.NotNull(repo.GetEmployee(e1.Id, c1.Id));
    }

    [Fact]
    public void RemoveCompany_BreaksAllLinks()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Cascade")!;
        var emp1 = repo.AddEmployee("E1", company)!;
        var emp2 = repo.AddEmployee("E2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}