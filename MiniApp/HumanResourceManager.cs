namespace EmployeeManagment
{
    internal class HumanResourceManager : IHumanResourceManager
    {
        public Department[] Departments { get; private set; } = new Department[0];

        public void AddDepartment(string name, int workerLimit, decimal salaryLimit)
        {
            if (FindDepartment(name) != null)
                throw new InvalidOperationException($"{name} department already exists.");

            Department department = new Department(name, workerLimit, salaryLimit);

            Department[] newDepartments = new Department[Departments.Length + 1];
            for (int i = 0; i < Departments.Length; i++)
                newDepartments[i] = Departments[i];

            newDepartments[Departments.Length] = department;
            Departments = newDepartments;
        }

        public Department[] GetDepartments()
        {
            return Departments;
        }

        public void EditDepartment(string name, string newName)
        {
            Department department = GetDepartment(name);

            Department? existing = FindDepartment(newName);
            if (existing != null && existing != department)
                throw new InvalidOperationException($"{newName} department already exists.");

            department.Name = newName;
        }

        public void AddEmployee(string fullName, string position, decimal salary, string departmentName)
        {
            GetDepartment(departmentName).AddEmployee(fullName, position, salary);
        }

        public void RemoveEmployee(string no, string departmentName)
        {
            GetDepartment(departmentName).RemoveEmployee(no);
        }

        public void EditEmployee(string no, decimal salary, string position)
        {
            foreach (Department department in Departments)
            {
                Employee? employee = department.FindEmployee(no);
                if (employee != null)
                {
                    department.EditEmployee(employee, salary, position);
                    return;
                }
            }

            throw new InvalidOperationException($"Employee {no} was not found.");
        }

        public Employee[] Search(string text)
        {
            if (TextHelper.CountCharacters(text) == 0)
                return new Employee[0];

            int count = 0;
            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (IsMatch(employee, text))
                        count++;
                }
            }

            Employee[] result = new Employee[count];
            int index = 0;
            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (IsMatch(employee, text))
                    {
                        result[index] = employee;
                        index++;
                    }
                }
            }

            return result;
        }

        public void ChangeEmployeeStatus(string no, EmployeeStatus status)
        {
            foreach (Department department in Departments)
            {
                Employee? employee = department.FindEmployee(no);
                if (employee != null)
                {
                    employee.Status = status;
                    return;
                }
            }

            throw new InvalidOperationException($"Employee {no} was not found.");
        }

        public void ChangeDepartmentStatus(string name, DepartmentStatus status)
        {
            GetDepartment(name).Status = status;
        }

        public Employee[] GetEmployeesByStatus(EmployeeStatus status)
        {
            int count = 0;
            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (employee.Status == status)
                        count++;
                }
            }

            Employee[] result = new Employee[count];
            int index = 0;
            foreach (Department department in Departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (employee.Status == status)
                    {
                        result[index] = employee;
                        index++;
                    }
                }
            }

            return result;
        }

        public Department[] GetDepartmentsByStatus(DepartmentStatus status)
        {
            int count = 0;
            foreach (Department department in Departments)
            {
                if (department.Status == status)
                    count++;
            }

            Department[] result = new Department[count];
            int index = 0;
            foreach (Department department in Departments)
            {
                if (department.Status == status)
                {
                    result[index] = department;
                    index++;
                }
            }

            return result;
        }

        public void RemoveDepartment(string name)
        {
            Department department = GetDepartment(name);
            if (department.Employees.Length > 0)
                throw new InvalidOperationException($"{department.Name} department has employees and cannot be removed.");

            Department[] newDepartments = new Department[Departments.Length - 1];
            int index = 0;
            foreach (Department current in Departments)
            {
                if (current != department)
                {
                    newDepartments[index] = current;
                    index++;
                }
            }

            Departments = newDepartments;
        }

        private static bool IsMatch(Employee employee, string text)
        {
            return TextHelper.Contains(employee.FullName, text)
                || TextHelper.Contains(employee.Position, text)
                || TextHelper.Contains(employee.No, text);
        }

        private Department? FindDepartment(string name)
        {
            foreach (Department department in Departments)
            {
                if (TextHelper.AreEqual(department.Name, name))
                    return department;
            }

            return null;
        }

        private Department GetDepartment(string name)
        {
            Department? department = FindDepartment(name);
            if (department == null)
                throw new InvalidOperationException($"{name} department was not found.");

            return department;
        }
    }
}
