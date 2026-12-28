namespace EmployeeManagment
{
    internal class Employee
    {
        private const int MinPositionLength = 2;
        private const int MinDepartmentLength = 2;
        private const decimal MinSalary = 250;

        private static int _count = 1000;

        private string _fullName = "";
        private string _position = "";
        private decimal _salary;
        private string _departmentName = "";

        public string No { get; }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (TextHelper.CountCharacters(value) == 0)
                    throw new ArgumentException("Full name cannot be empty.");

                _fullName = value;
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (TextHelper.CountCharacters(value) < MinPositionLength)
                    throw new ArgumentException($"Position must be at least {MinPositionLength} characters long.");

                _position = value;
            }
        }

        public decimal Salary
        {
            get => _salary;
            set
            {
                if (value < MinSalary)
                    throw new ArgumentException($"Salary cannot be less than {MinSalary}.");

                _salary = value;
            }
        }

        public string DepartmentName
        {
            get => _departmentName;
            set
            {
                if (TextHelper.CountCharacters(value) < MinDepartmentLength)
                    throw new ArgumentException($"Department name must be at least {MinDepartmentLength} characters long.");

                _departmentName = value;
            }
        }

        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        public Employee(string fullName, string position, decimal salary, string departmentName)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            DepartmentName = departmentName;

            _count++;
            No = TextHelper.GetPrefix(departmentName) + _count;
        }

        public override string ToString() =>
            $"{No} | {FullName} | {Position} | {Salary} AZN | {DepartmentName} | {Status}";
    }
}
