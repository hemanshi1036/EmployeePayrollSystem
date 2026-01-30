using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePayrollSystem.Model
{
    public abstract class Employee
    {
        public int id {  get; set; }
        public String name { get; set; }   

        public String department { get; set; }

        public virtual double CalculateSalary()
        {
            return 0;
        }
    }
}
