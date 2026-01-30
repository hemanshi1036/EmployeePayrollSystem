using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePayrollSystem.Model
{
    class FullTimeEmployee : Employee
    {
        public double MonthlySalary;
        public double Bounce;

        public override double CalculateSalary()
        {
            return MonthlySalary*12 + Bounce;
            
        }
    }
}
