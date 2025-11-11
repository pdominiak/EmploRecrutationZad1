using EmploRecrutation.Domain.Interfaces;
using EmploRecrutation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepositor) 
        {
            _employeeRepository = employeeRepositor;
        }

        public void SeedData(List<Employee> list)
        {
            foreach (Employee emp in list) {
                _employeeRepository.AddEmployee(emp);
            }
        }
        public int? GetSuperiorRowOfEmployee(int employeeId, int superiorId)
        {
            int tempId = employeeId;
            int counter = 0;
            while (tempId != superiorId)
            {
                var employee = _employeeRepository.GetEmployeeById(tempId);
                if (employee == null || employee.SuperiorId == null) return -1;
                tempId = (int)employee.SuperiorId;
                counter++;
            }
            return counter;
        }

    }
}
