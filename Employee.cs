namespace EmployeeSchedulingSystem
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department Department { get; set; }

        public Employee( 
        int id, 
        string name, 
        Department department
            )
        {
            Id = id;
            Name = name;
            Department = department;
        }
    }
}
