// See https://aka.ms/new-console-template for more information
using EmploRecrutation.Domain.Interfaces;
using EmploRecrutation.Domain.Models;
using EmploRecrutation.Infrastructure.Repositories;
using EmploRecrutation.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


class Program
{
    static void Main(string[] args)
    {
        var host = CreateHost(args); // konfiguracja DI

        var employeeService = host.Services.GetRequiredService<EmployeeService>();
        var employeeStructureService = host.Services.GetRequiredService<EmployeeStructureService>();

        var employeesSeedList = GetSeedingListOfEmployyes();
        employeeService.SeedData(employeesSeedList);

        Console.WriteLine(employeeService.GetSuperiorRowOfEmployee(1,4));
        employeeStructureService.FillEmployeesStructure(employeesSeedList);

    }
    
    static IHost CreateHost(string[] args) =>
        Host.CreateDefaultBuilder(args)
        .ConfigureServices(ConfigureServices)
        .Build();

    static void ConfigureServices(IServiceCollection services)
    {
        services.AddTransient<IEmployeeRepository, EmployeeRepository>();
        services.AddTransient<EmployeeService>();
        services.AddTransient<IEmployeeStructureRepository, EmployeeStructureRepository>();
        services.AddTransient<EmployeeStructureService>();
    }

    static List<Employee> GetSeedingListOfEmployyes()
    {
        var employees = new List<Employee>()
        {
            new Employee()
            {
                Id = 1,
                Name = "Test1",
                SuperiorId = 0
            },
            new Employee()
            {
                Id = 2,
                Name = "Test2",
                SuperiorId = 1
            },
            new Employee()
            {
                Id = 3,
                Name = "Test3",
                SuperiorId = 2
            },
            new Employee()
            {
                Id = 4,
                Name = "Test4",
                SuperiorId = 3
            },
            new Employee()
            {
                Id = 5,
                Name = "Test5",
                SuperiorId = 4
            },
            new Employee()
            {
                Id = 6,
                Name = "Test6",
                SuperiorId = 2
            },
        };
        return employees;
    }
}