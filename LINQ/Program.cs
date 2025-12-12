// List of numbers
using LINQ;

var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 25, 30 };

// List of strings
var cities = new List<string> { "New York", "London", "Tokyo", "Paris", "Berlin", "Sydney", "Toronto", "Mumbai", "Barcelona" };

// List of employees
var employees = new List<Employee>
{
new Employee { Id = 1, Name = "John Smith", Department = "IT", Salary = 75000, Age = 28 },
new Employee { Id = 2, Name = "Sarah Johnson", Department = "HR", Salary = 65000, Age = 32 },
new Employee { Id = 3, Name = "Mike Wilson", Department = "IT", Salary = 85000, Age = 35 },
new Employee { Id = 4, Name = "Emily Davis", Department = "Finance", Salary = 70000, Age = 29 },
new Employee { Id = 5, Name = "David Brown", Department = "IT", Salary = 95000, Age = 40 },
new Employee { Id = 6, Name = "Lisa Garcia", Department = "Marketing", Salary = 60000, Age = 26 },
new Employee { Id = 7, Name = "Robert Taylor", Department = "Finance", Salary = 80000, Age = 38 },
new Employee { Id = 8, Name = "Jennifer Lee", Department = "HR", Salary = 55000, Age = 24 }
};

var orders = new List<Order>
{
new Order { Id = 1, CustomerName = "Alice", Amount = 150.50m, OrderDate = new DateTime(2024, 1, 15) },
new Order { Id = 2, CustomerName = "Bob", Amount = 89.99m, OrderDate = new DateTime(2024, 2, 10) },
new Order { Id = 3, CustomerName = "Alice", Amount = 200.00m, OrderDate = new DateTime(2024, 1, 25) },
new Order { Id = 4, CustomerName = "Charlie", Amount = 75.25m, OrderDate = new DateTime(2024, 3, 5) },
new Order { Id = 5, CustomerName = "Bob", Amount = 120.75m, OrderDate = new DateTime(2024, 2, 20) },
new Order { Id = 6, CustomerName = "Diana", Amount = 300.00m, OrderDate = new DateTime(2024, 1, 30) }
};




var EvenNumber = numbers.Where(n => n % 2 == 0);
//foreach (var num in EvenNumber)
//{
//    Console.WriteLine(num);
//}
var citiesStartingWithTorL = cities.Where(city => city.StartsWith("T") || city.StartsWith("L"));
//foreach (var city in citiesStartingWithTorL)
//{
//    Console.WriteLine(city);
//}
var highSalaryEmployees = employees.Where(emp => emp.Salary > 70000);
//foreach (var emp in highSalaryEmployees)
//{
//    Console.WriteLine($"{emp.Name} - {emp.Salary}");
//}
var YoungEmployees = employees.Where(emp => emp.Age < 30);
//foreach (var emp in YoungEmployees)
//{
//    Console.WriteLine($"{emp.Name} - {emp.Age}");
//}
var squaredNumbers = numbers.Select(n => n * n);
//foreach (var num in squaredNumbers)
//{
//    Console.WriteLine(num);
//}
var CitiesCount = cities.Select(city => $"{city} ({city.Length})");
//foreach (var city in CitiesCount)
//{
//    Console.WriteLine($"{city}");
//}
var employeeNames = employees.Select(emp => emp.Name);
//foreach (var name in employeeNames)
//{
//    Console.WriteLine(name);
//}
var averageSalary = employees.Average(emp => emp.Salary);
var EmployeeAvarageSalary = employees
   .Where(emp => emp.Salary > averageSalary)
   .Select(emp => new { emp.Name, emp.Department, emp.Salary });

//foreach (var employee in employees)
//{
//    Console.WriteLine($"{employee.Name} - {employee.Department} - {employee.Salary} ");
//}
var citiesOrder = cities.OrderBy(city => city);
//foreach (var city in citiesOrder)
//{
//    Console.WriteLine(city);
//}
var OrderEmployeeBySalary = employees.OrderByDescending(emp => emp.Salary);
//foreach (var employee in OrderEmployeeBySalary)
//{
//    Console.WriteLine(employee.Salary);
//}
var OrderAgeAndDepartment = employees
    .OrderBy(emp => emp.Age)
    .ThenBy(emp => emp.Department);
//foreach (var emp in OrderAgeAndDepartment)
//{
//    Console.WriteLine($"{emp.Department} - {emp.Age}");
//}
var DescNumbers  = employees.OrderByDescending (emp => emp.Salary);
//foreach(var employee in DescNumbers)
//{
//    Console.WriteLine(employee.Salary);
//}

var groupedCountByDepartment = employees
    .GroupBy(emp => emp.Department)
    .Select(group => new { Department = group.Key, Count = group.Count() });

//foreach (var group in groupedCountByDepartment)
//{
//    Console.WriteLine($"{group.Department} - {group.Count}");
//}

var customersTotalOrders = orders
    .GroupBy(order => order.CustomerName)
    .Select(group => new { CustomerName = group.Key, TotalAmount = group.Sum(order => order.Amount) });
//foreach (var customer in customersTotalOrders)
//{
//    Console.WriteLine($"{customer.CustomerName} - {customer.TotalAmount}");
//}
var GroupNumbersEvenOdd = numbers
    .GroupBy(num => num % 2 == 0 ? "Even" : "Odd")
    .ToDictionary(x => x.Key);
//foreach ( var group in GroupNumbersEvenOdd)
//{
//    Console.WriteLine(group.Key);
//    foreach( var g in group.Value)
//    {
//        Console.WriteLine(g);
//    }
//}

var AverageAllSalary = employees.Average(emp => emp.Salary);
//foreach (var emp in employees)
//{
//    Console.WriteLine($"{emp.Salary}");
//}







var AverageAllEmployeeSalary = employees
    .GroupBy(emp => emp.Department)
    .Select(group => new { Department = group.Key, AverageSalary = group.Average(emp => emp.Salary), Count = group.Count() });


//foreach (var x in AverageAllEmployeeSalary)
//{
//    Console.WriteLine($"{x.Department} - {x.AverageSalary} - {x.Count}");
//}


var SumNumbers = numbers.Where(n => n % 2 == 0).Sum();
var CountNumbers = numbers.Where(n => n > 5).Count();
//Console.WriteLine($"Sum of even numbers: {SumNumbers}");
//Console.WriteLine($"Count of numbers greater than 5: {CountNumbers}");


var MaxAge = employees.Max(emp => emp.Age);
var MinAge = employees.Min(emp => emp.Age);
//Console.WriteLine($"Max Age: {MaxAge}");
//Console.WriteLine($"Min Age: {MinAge}");




















