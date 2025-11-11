using EmploRecrutation.Domain.Interfaces;
using EmploRecrutation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Infrastructure.Repositories
{
    public class EmployeeStructureRepository : IEmployeeStructureRepository
    {

        List<EmployeeStructure> _employees;
        public EmployeeStructureRepository()
        {
            _employees = new List<EmployeeStructure>();
        }
        public void AddEmployeeStructure(EmployeeStructure employeeStructure)
        {
            _employees.Add(employeeStructure);
        }
    }
}
