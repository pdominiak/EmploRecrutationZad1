using EmploRecrutation.Domain.Interfaces;
using EmploRecrutation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        List<Employee> _employees;
        public EmployeeRepository() 
        { 
            _employees = new List<Employee>();
        }

        public void AddEmployee(Employee employee)
        {
            if (employee.Id != 0) { // id =0 -> umowny "najwyzszy w hierarchii"
                var superior = GetEmployeeById(employee.SuperiorId);
                if(superior != null)
                {
                    employee.Superior = superior;
                    _employees.Add(employee);
                    return;
                }              
            }
            _employees.Add(employee);
        }
        public Employee GetEmployeeById(int? id) =>
            _employees.FirstOrDefault(emp => emp.Id == id);
    }
}
