using System;
using EmployeePayrollSystem.Services;

namespace EmployeePayrollSystem
{
    class Program
    {
        static void Main()
        {
            EmployeeService service = new EmployeeService();

            while (true)
            {
                Console.WriteLine("\n1. Add Employee");
                Console.WriteLine("2. View Employees");
                Console.WriteLine("3. Remove Employee");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Sort By Department");
                Console.WriteLine("6. Exit");
                Console.Write("Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1) service.AddEmployee();
                else if (choice == 2) service.ViewEmployees();
                else if (choice == 3)
                {
                    Console.WriteLine("Enter the ID to Remove: ");
                    int empid = Convert.ToInt32(Console.ReadLine());

                    bool isremoved = service.RemoveEmployee(empid);
                    if (isremoved)
                    {
                        Console.WriteLine("data is removed");
                    }
                    else
                    {
                        Console.WriteLine("your id not match");
                    }
                }
                else if(choice == 4)
                {
                    Console.WriteLine("Enter the ID to Update: ");
                    int upid = Convert.ToInt32(Console.ReadLine());
                    service.UpdateEmployee(upid);
                }

                else if (choice == 5) service.SortByDepartment();
                        
               
            }
        }
    }
}
