namespace EmployeeManagment
{
    internal interface IHumanResourceManager
    {
        Department[] Departments { get; }

        void AddDepartment(string name, int workerLimit, decimal salaryLimit);
        Department[] GetDepartments();
        void EditDepartment(string name, string newName);
        void AddEmployee(string fullName, string position, decimal salary, string departmentName);
        void RemoveEmployee(string no, string departmentName);
        void EditEmployee(string no, decimal salary, string position);
        Employee[] Search(string text);
        void ChangeEmployeeStatus(string no, EmployeeStatus status);
        void ChangeDepartmentStatus(string name, DepartmentStatus status);
        Employee[] GetEmployeesByStatus(EmployeeStatus status);
        Department[] GetDepartmentsByStatus(DepartmentStatus status);
        void RemoveDepartment(string name);
    }
}
