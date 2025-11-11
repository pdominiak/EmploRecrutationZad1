using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploRecrutation.Domain.Models
{
    public class EmployeeStructure
    {
        public Employee Employee { get; set; }
        public List<Employee> FirstRowSubordinates { get; set; } = default;
    }
}
