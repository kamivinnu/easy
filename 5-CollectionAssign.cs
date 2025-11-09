using System;
using System.Collections.Generic;
using System.Linq;

// (Assuming the Employee class from the previous interaction is available here)
// ... [The Employee class definition goes here] ...

public class CollectionDemo
{
    public static void Main(string[] args)
    {
        // --- 1. List Operations and User Input ---
        Task1_ListOperations();

        // --- 2. Array to List Conversion ---
        Console.WriteLine("\n" + new string('-', 40));
        Task2_ArrayToList();

        // --- 3. List to Array Conversion ---
        Console.WriteLine("\n" + new string('-', 40));
        Task3_ListToArray();
    }

    // --- Task 1: List Operations (User Input, Max Salary, Search) ---
    public static void Task1_ListOperations()
    {
        Console.WriteLine("--- 1. List Operations (User Input, Max Salary, Search) ---");
        // 1. Declare a List of Employee class objects
        List<Employee> employeeList = new List<Employee>();
        string continueInput = "yes";

        // Accept details for Employees in a loop
        while (continueInput.ToLower() == "yes")
        {
            try
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Basic Salary (10000.00 to 100000.00): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal basic))
                {
                    Console.WriteLine("Invalid salary format. Skipping this employee.");
                    continue;
                }

                Console.Write("Enter Department Number (> 0): ");
                if (!short.TryParse(Console.ReadLine(), out short deptNo))
                {
                    Console.WriteLine("Invalid department number format. Skipping this employee.");
                    continue;
                }

                // Create and add the new Employee object
                Employee newEmp = new Employee(name, basic, deptNo);
                employeeList.Add(newEmp);
                Console.WriteLine($"Employee {newEmp.EmpNo} added successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }

            Console.Write("Do you want to add another employee? (yes/no): ");
            continueInput = Console.ReadLine();
        }

        // --- Display the Employee with highest Salary ---
        if (employeeList.Count > 0)
        {
            // Use LINQ (Language Integrated Query) to find the employee with the max Basic salary
            Employee highestPaid = employeeList.OrderByDescending(e => e.Basic).FirstOrDefault();
            
            // Note: If you want to use the calculated Net Salary, replace e.Basic with e.GetNetSalary()
            // Employee highestPaid = employeeList.OrderByDescending(e => e.GetNetSalary()).FirstOrDefault();


            Console.WriteLine("\n**Employee with the HIGHEST Basic Salary:**");
            Console.WriteLine(highestPaid);
        }

        // --- Accept EmpNo to be searched. Display all details ---
        Console.Write("\nEnter Employee No. to search: ");
        if (int.TryParse(Console.ReadLine(), out int searchEmpNo))
        {
            // Use LINQ's FirstOrDefault() for efficient search
            Employee foundEmp = employeeList.FirstOrDefault(e => e.EmpNo == searchEmpNo);

            if (foundEmp != null)
            {
                Console.WriteLine("\n**Employee Found:**");
                Console.WriteLine(foundEmp);
                Console.WriteLine($"Net Salary: {foundEmp.GetNetSalary():C}");
            }
            else
            {
                Console.WriteLine($"Employee with EmpNo {searchEmpNo} not found.");
            }
        }

        // --- Display details for the Nth Employee ---
        Console.Write("\nEnter the position (N) of the employee to display (1 to {0}): ", employeeList.Count);
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0 && n <= employeeList.Count)
        {
            // List is 0-indexed, so we use n - 1
            Employee nthEmp = employeeList[n - 1]; 
            Console.WriteLine($"\n**Details for the {n}{(n == 1 ? "st" : n == 2 ? "nd" : n == 3 ? "rd" : "th")} Employee:**");
            Console.WriteLine(nthEmp);
        }
        else
        {
            Console.WriteLine("Invalid position entered.");
        }
    }

    // --- Task 2: Array to List Conversion ---
    public static void Task2_ArrayToList()
    {
        Console.WriteLine("--- 2. Array of Employee objects to List<Employee> ---");
        
        // 1. Create an array of Employee objects.
        Employee[] employeeArray = new Employee[]
        {
            new Employee("Alice", 30000M, 10), // EmpNo will be 1 (if run after Task 1, EmpNo will continue)
            new Employee("Bob", 45000M, 20),   // EmpNo will be 2
            new Employee("Eve", 60000M, 10)    // EmpNo will be 3
        };

        // 2. Convert it to a List<Employee>
        List<Employee> newListFromArr = employeeArray.ToList();

        // 3. Display all the Employees in the list.
        Console.WriteLine("\nEmployees in the List (converted from Array):");
        foreach (Employee emp in newListFromArr)
        {
            Console.WriteLine(emp);
        }
    }

    // --- Task 3: List to Array Conversion ---
    public static void Task3_ListToArray()
    {
        Console.WriteLine("--- 3. List<Employee> to Array Conversion ---");

        // 1. Create a List<Employee> (can reuse the one from Task 2 or create a new one)
        List<Employee> listForConversion = new List<Employee>
        {
            new Employee("Zara", 80000M, 30),
            new Employee("Xavier", 90000M, 40)
        };

        // 2. Convert it to an array.
        Employee[] newArrayFromList = listForConversion.ToArray();

        // 3. Display all the array elements.
        Console.WriteLine("\nEmployees in the Array (converted from List):");
        for (int i = 0; i < newArrayFromList.Length; i++)
        {
            Console.WriteLine($"Array Index {i}: {newArrayFromList[i]}");
        }
    }
}