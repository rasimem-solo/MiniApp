using EmployeeManagment;

IHumanResourceManager manager = new HumanResourceManager();
bool isRunning = true;

try
{
    while (isRunning)
    {
        PrintMenu();
        int choice = ConsoleHelper.ReadNumber("Choice: ", 0);
        Console.WriteLine();

        try
        {
            RunChoice(choice);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nInput ended.");
}

void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("1. Show departments");
    Console.WriteLine("2. Add department");
    Console.WriteLine("3. Rename department");
    Console.WriteLine("4. Show employees");
    Console.WriteLine("5. Add employee");
    Console.WriteLine("6. Edit employee");
    Console.WriteLine("7. Remove employee");
    Console.WriteLine("8. Search employees");
    Console.WriteLine("9. Change employee status");
    Console.WriteLine("10. Change department status");
    Console.WriteLine("11. Show employees by status");
    Console.WriteLine("12. Show departments by status");
    Console.WriteLine("13. Remove department");
    Console.WriteLine("0. Exit");
}

void RunChoice(int choice)
{
    switch (choice)
    {
        case 1: ShowDepartments(); break;
        case 2: AddDepartment(); break;
        case 3: RenameDepartment(); break;
        case 4: ShowEmployees(); break;
        case 5: AddEmployee(); break;
        case 6: EditEmployee(); break;
        case 7: RemoveEmployee(); break;
        case 8: SearchEmployees(); break;
        case 9: ChangeEmployeeStatus(); break;
        case 10: ChangeDepartmentStatus(); break;
        case 11: ShowEmployeesByStatus(); break;
        case 12: ShowDepartmentsByStatus(); break;
        case 13: RemoveDepartment(); break;
        case 0: isRunning = false; break;
        default: Console.WriteLine("There is no such option."); break;
    }
}

void ShowDepartments()
{
    Department[] departments = manager.GetDepartments();
    if (departments.Length == 0)
        Console.WriteLine("No departments yet.");

    foreach (Department department in departments)
        Console.WriteLine(department);
}

void AddDepartment()
{
    string name = ConsoleHelper.ReadText("Department name: ");
    int workerLimit = ConsoleHelper.ReadNumber("Worker limit: ", 1);
    int salaryLimit = ConsoleHelper.ReadNumber("Salary limit: ", 250);

    manager.AddDepartment(name, workerLimit, salaryLimit);
    Console.WriteLine("Department added.");
}

void RenameDepartment()
{
    string name = ConsoleHelper.ReadText("Current name: ");
    string newName = ConsoleHelper.ReadText("New name: ");

    manager.EditDepartment(name, newName);
    Console.WriteLine("Department renamed.");
}

void ShowEmployees()
{
    int count = 0;
    foreach (Department department in manager.GetDepartments())
    {
        foreach (Employee employee in department.Employees)
        {
            Console.WriteLine(employee);
            count++;
        }
    }

    if (count == 0)
        Console.WriteLine("No employees yet.");
}

void AddEmployee()
{
    string departmentName = ConsoleHelper.ReadText("Department name: ");
    string fullName = ConsoleHelper.ReadText("Full name: ");
    string position = ConsoleHelper.ReadText("Position: ");
    int salary = ConsoleHelper.ReadNumber("Salary: ", 250);

    manager.AddEmployee(fullName, position, salary, departmentName);
    Console.WriteLine("Employee added.");
}

void EditEmployee()
{
    string no = ConsoleHelper.ReadText("Employee number: ");
    int salary = ConsoleHelper.ReadNumber("New salary: ", 250);
    string position = ConsoleHelper.ReadText("New position: ");

    manager.EditEmployee(no, salary, position);
    Console.WriteLine("Employee updated.");
}

void RemoveEmployee()
{
    string departmentName = ConsoleHelper.ReadText("Department name: ");
    string no = ConsoleHelper.ReadText("Employee number: ");

    manager.RemoveEmployee(no, departmentName);
    Console.WriteLine("Employee removed.");
}

void SearchEmployees()
{
    Employee[] employees = manager.Search(ConsoleHelper.ReadText("Search: "));
    if (employees.Length == 0)
        Console.WriteLine("Nothing found.");

    foreach (Employee employee in employees)
        Console.WriteLine(employee);
}

EmployeeStatus ReadEmployeeStatus()
{
    Console.WriteLine("1. Active  2. OnLeave  3. Resigned  4. Blocked");
    return (EmployeeStatus)ConsoleHelper.ReadNumber("Status: ", 1, 4);
}

DepartmentStatus ReadDepartmentStatus()
{
    Console.WriteLine("1. Active  2. Inactive");
    return (DepartmentStatus)ConsoleHelper.ReadNumber("Status: ", 1, 2);
}

void ChangeEmployeeStatus()
{
    string no = ConsoleHelper.ReadText("Employee number: ");

    manager.ChangeEmployeeStatus(no, ReadEmployeeStatus());
    Console.WriteLine("Employee status changed.");
}

void ChangeDepartmentStatus()
{
    string name = ConsoleHelper.ReadText("Department name: ");

    manager.ChangeDepartmentStatus(name, ReadDepartmentStatus());
    Console.WriteLine("Department status changed.");
}

void ShowEmployeesByStatus()
{
    Employee[] employees = manager.GetEmployeesByStatus(ReadEmployeeStatus());
    if (employees.Length == 0)
        Console.WriteLine("Nothing found.");

    foreach (Employee employee in employees)
        Console.WriteLine(employee);
}

void ShowDepartmentsByStatus()
{
    Department[] departments = manager.GetDepartmentsByStatus(ReadDepartmentStatus());
    if (departments.Length == 0)
        Console.WriteLine("Nothing found.");

    foreach (Department department in departments)
        Console.WriteLine(department);
}

void RemoveDepartment()
{
    manager.RemoveDepartment(ConsoleHelper.ReadText("Department name: "));
    Console.WriteLine("Department removed.");
}
