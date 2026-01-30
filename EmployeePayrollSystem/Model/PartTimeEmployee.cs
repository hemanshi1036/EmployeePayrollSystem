using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePayrollSystem.Model
{
    class PartTimeEmployee : Employee
    {
        public double HourlyRate;
        public int HoursWorked;

        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
}
