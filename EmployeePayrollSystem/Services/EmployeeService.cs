using EmployeePayrollSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePayrollSystem.Services
{
    class EmployeeService
    {
        List<Employee> employees = new List<Employee>();


        public void AddEmployee()
        {
            Console.WriteLine("1. Full Time Employee");
            Console.WriteLine("2. Part Time Employee");
            Console.Write("Select Type: ");
            int type = Convert.ToInt32(Console.ReadLine());

            if (type == 1)
            {
                FullTimeEmployee emp = new FullTimeEmployee();

                Console.Write("Id: ");
                emp.id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Name: ");
                emp.name = Console.ReadLine();

                Console.Write("Department: ");
                emp.department = Console.ReadLine();

                Console.Write("Monthly Salary: ");
                emp.MonthlySalary = Convert.ToDouble(Console.ReadLine());

                Console.Write("Bounce: ");
                emp.Bounce = Convert.ToDouble(Console.ReadLine());

                employees.Add(emp);
            }
            else if (type == 2)
            {
                PartTimeEmployee emp = new PartTimeEmployee();

                Console.Write("Id: ");
                emp.id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Name: ");
                emp.name = Console.ReadLine();

                Console.Write("Department: ");
                emp.department = Console.ReadLine();

                Console.Write("Hourly Rate: ");
                emp.HourlyRate = Convert.ToDouble(Console.ReadLine());

                Console.Write("Hours Worked: ");
                emp.HoursWorked = Convert.ToInt32(Console.ReadLine());

                employees.Add(emp);
            }

            Console.WriteLine("Employee Added Successfully");
        }
        public void ViewEmployees()
        {
            foreach (Employee emp in employees)
            {
                Console.WriteLine(
                    $"Id: {emp.id}, Name: {emp.name}, Salary(Year): {emp.CalculateSalary()}"
                );
            }
        }

        public bool RemoveEmployee(int id)
        {
            var emp = employees.FirstOrDefault(x => x.id == id);

            if (emp != null)
            {
                employees.Remove(emp);
                return true;
            }
            else
            {
                return false;
            }

        }
        public void UpdateEmployee(int id)
        {
            var upe = employees.FirstOrDefault(x => x.id == id);

            if (upe == null) {
                Console.WriteLine("Employee Not Found.");

            }
            else
            {
                Console.Write("Enter New Name: ");
                upe.name = Console.ReadLine();

                if (upe is FullTimeEmployee ft)
                {
                    Console.Write("Enter Monthly Salary: ");
                    ft.MonthlySalary = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter Bonus: ");
                    ft.Bounce = Convert.ToDouble(Console.ReadLine());
                }
                else if (upe is PartTimeEmployee pt)
                {
                    Console.Write("Enter Hourly Rate: ");
                    pt.HourlyRate = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter Hours Worked: ");
                    pt.HoursWorked = Convert.ToInt32(Console.ReadLine());
                }

                Console.WriteLine("Employee Updated Successfully");

            }
        }
        public void SortByDepartment()
        {
            var sortedList = employees.OrderBy(e => e.department).ToList();
            foreach (Employee emp in sortedList)
            {
                Console.WriteLine(
                    $"Id: {emp.id}, Name: {emp.name}, Department: {emp.department}, Salary(Year): {emp.CalculateSalary()}"
                );
            }
        }
    
    }
}
