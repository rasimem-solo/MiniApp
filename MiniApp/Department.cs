namespace EmployeeManagment
{
    internal class Department
    {
        private const int MinNameLength = 2;
        private const int MinWorkerLimit = 1;
        private const decimal MinSalaryLimit = 250;

        private string _name = "";
        private int _workerLimit;
        private decimal _salaryLimit;

        public string Name
        {
            get => _name;
            set
            {
                if (TextHelper.CountCharacters(value) < MinNameLength)
                    throw new ArgumentException($"Department name must be at least {MinNameLength} characters long.");

                _name = value;

                foreach (Employee employee in Employees)
                    employee.DepartmentName = value;
            }
        }

        public int WorkerLimit
        {
            get => _workerLimit;
            set
            {
                if (value < MinWorkerLimit)
                    throw new ArgumentException($"Worker limit cannot be less than {MinWorkerLimit}.");

                if (value < Employees.Length)
                    throw new ArgumentException("Worker limit cannot be less than the current number of employees.");

                _workerLimit = value;
            }
        }

        public decimal SalaryLimit
        {
            get => _salaryLimit;
            set
            {
                if (value < MinSalaryLimit)
                    throw new ArgumentException($"Salary limit cannot be less than {MinSalaryLimit}.");

                if (value < CalcTotalSalary())
                    throw new ArgumentException("Salary limit cannot be less than the current total salary.");

                _salaryLimit = value;
            }
        }

        public Employee[] Employees { get; private set; } = new Employee[0];

        public DepartmentStatus Status { get; set; } = DepartmentStatus.Active;

        public Department(string name, int workerLimit, decimal salaryLimit)
        {
            Name = name;
            WorkerLimit = workerLimit;
            SalaryLimit = salaryLimit;
        }

        public decimal CalcSalaryAverage()
        {
            if (Employees.Length == 0)
                return 0;

            return CalcTotalSalary() / Employees.Length;
        }

        public void AddEmployee(string fullName, string position, decimal salary)
        {
            if (Employees.Length >= WorkerLimit)
                throw new InvalidOperationException($"{Name} department is full. Worker limit: {WorkerLimit}.");

            CheckSalaryLimit(CalcTotalSalary() + salary);

            Employee employee = new Employee(fullName, position, salary, Name);

            Employee[] newEmployees = new Employee[Employees.Length + 1];
            for (int i = 0; i < Employees.Length; i++)
                newEmployees[i] = Employees[i];

            newEmployees[Employees.Length] = employee;
            Employees = newEmployees;
        }

        public void RemoveEmployee(string no)
        {
            Employee? employee = FindEmployee(no);
            if (employee == null)
                throw new InvalidOperationException($"Employee {no} was not found in {Name} department.");

            Employee[] newEmployees = new Employee[Employees.Length - 1];
            int index = 0;
            foreach (Employee current in Employees)
            {
                if (current != employee)
                {
                    newEmployees[index] = current;
                    index++;
                }
            }

            Employees = newEmployees;
        }

        public void EditEmployee(Employee employee, decimal salary, string position)
        {
            CheckSalaryLimit(CalcTotalSalary() - employee.Salary + salary);

            decimal oldSalary = employee.Salary;
            employee.Salary = salary;

            try
            {
                employee.Position = position;
            }
            catch (ArgumentException)
            {
                employee.Salary = oldSalary;
                throw;
            }
        }

        public Employee? FindEmployee(string no)
        {
            foreach (Employee employee in Employees)
            {
                if (TextHelper.AreEqual(employee.No, no))
                    return employee;
            }

            return null;
        }

        private decimal CalcTotalSalary()
        {
            decimal total = 0;
            foreach (Employee employee in Employees)
                total += employee.Salary;

            return total;
        }

        private void CheckSalaryLimit(decimal newTotal)
        {
            if (newTotal > SalaryLimit)
                throw new InvalidOperationException($"{Name} department salary limit exceeded. Limit: {SalaryLimit}.");
        }

        public override string ToString() =>
            $"{Name} | Employees: {Employees.Length}/{WorkerLimit} | Salary limit: {SalaryLimit} AZN | Average: {CalcSalaryAverage()} AZN | {Status}";
    }
}
