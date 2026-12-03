using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var repo = CreateRepo(false);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        // Arrange
        var repo = CreateRepo(true);

        // Act
        var company = repo.AddCompany("Alpha");

        // Assert
        Assert.NotNull(company);
        Assert.Equal(1, company!.Id);
        Assert.Contains(company, repo.Context.Companies);
    }

    [Fact]
    public void AddCompanies_SetsCorrectIds()
    {
        // Arrange
        var repo = CreateRepo(true);

        // Act
        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;
        var c3 = repo.AddCompany("C")!;

        // Assert
        Assert.Equal(1, c1.Id);
        Assert.Equal(2, c2.Id);
        Assert.Equal(3, c3.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        // Arrange
        var repo = CreateRepo(true);
        repo.AddCompany("X");
        repo.AddCompany("Y");

        // Act
        var list = repo.GetCompanies().ToList();

        // Assert
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetCompany_ByValidId_ReturnsCompany()
    {
        // Arrange
        var repo = CreateRepo(true);
        var created = repo.AddCompany("Z")!;

        // Act
        var found = repo.GetCompany(created.Id);

        // Assert
        Assert.Same(created, found);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_ByInvalidId_ReturnsNull(int id)
    {
        // Arrange
        var repo = CreateRepo(true);

        // Act
        var result = repo.GetCompany(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        // Arrange
        var repo = CreateRepo(true);
        var company = repo.AddCompany("Old")!;
        company.Name = "New";

        // Act
        var updated = repo.UpdateCompany(company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
        Assert.Equal(company.Id, updated.Id);
    }

    [Fact]
    public void RemoveCompany_ClearsEmployeesAndRemovesFromContext()
    {
        // Arrange
        var repo = CreateRepo(true);
        var company = repo.AddCompany("DelMe")!;
        var emp1 = repo.AddEmployee("E1", company)!;
        var emp2 = repo.AddEmployee("E2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        
        Assert.Empty(company.Employees);
        
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}