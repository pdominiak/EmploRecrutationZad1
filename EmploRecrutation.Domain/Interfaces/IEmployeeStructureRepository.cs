using EmploRecrutation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Domain.Interfaces
{
    public interface IEmployeeStructureRepository
    {
        void AddEmployeeStructure(EmployeeStructure employeeStructure);
    }
}
