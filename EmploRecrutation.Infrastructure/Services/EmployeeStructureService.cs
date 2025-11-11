using EmploRecrutation.Domain.Interfaces;
using EmploRecrutation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Infrastructure.Services
{
    public class EmployeeStructureService : IEmployeeStructureService
    {
        IEmployeeStructureRepository _employeeStructureRepository { get; set; }
        public EmployeeStructureService(IEmployeeStructureRepository employeeStructureRepository) 
        { 
            _employeeStructureRepository = employeeStructureRepository;
        }

        public void FillEmployeesStructure(List<Employee> employees)
        {
            foreach (Employee employee in employees) {

                var employeeStructure = new EmployeeStructure();
                employeeStructure.Employee = employee;

                var listOf1RowSubordinates = employees.Where(emp => emp.SuperiorId == employee.Id).ToList();
                if (listOf1RowSubordinates != null) {
                    employeeStructure.FirstRowSubordinates = listOf1RowSubordinates;
                }

                _employeeStructureRepository.AddEmployeeStructure(employeeStructure);
            }
        }
    }
}
