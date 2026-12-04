using System.Text.Json;

namespace EmployeeSchedulingSystem
{
    public class ScheduleManager
    {
        private List<Employee> employees = new();
        private List<Shift> shifts = new();

        // case 1
        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        // case 2
        public void RemoveEmployee(Employee employee)
        {
            employees.Remove(employee);
        }

        // case 3
        public void AddShift(Shift shift) 
        { 
            shifts.Add(shift); 
        }

        // case 4
        public void RemoveShift(Shift shift)
        {
            shifts.Remove(shift);
        }

        // case 5
        public void AssignEmployeeToShift(Employee employee, Shift shift)
        {
            shift.Employees.Add(employee);

            Console.WriteLine(
                $"{employee.Name} assigned to {shift.ShiftName}");
        }

        // case 6
        public void ViewEmployees()
        {
            Console.WriteLine("\n==== Employees ====");
            foreach(Employee employee in employees)
            {
                Console.WriteLine($"\nID: {employee.Id}");
                Console.WriteLine($"Name: {employee.Name}");
                Console.WriteLine($"Department: {employee.Department}\n");
            }
            Console.WriteLine("===================\n");
        }

        // case 7
        public void ViewShifts()
        {
            Console.WriteLine("\n==== Shifts ====");
            foreach(Shift shift in shifts)
            {
                Console.WriteLine($"\nID: {shift.Id}");
                Console.WriteLine($"Name: {shift.ShiftName}");
                Console.WriteLine($"Date: {shift.ShiftDate}");
                Console.WriteLine($"Starting Time: {shift.StartTime}");
                Console.WriteLine($"Ending Time: {shift.EndTime}");
                Console.WriteLine($"Employee('s) Assigned: {shift.Employees.Count()}\n");
            }
            Console.WriteLine("================\n");
        }

        // case 8
        public Employee? SearchEmployee(string name)
        {
            return employees.FirstOrDefault(
                e => e.Name.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase));
        }

        // case 9
        public Employee? GetEmployeeById(int id)
        {
            return employees.FirstOrDefault(
                e => e.Id == id);
        }

        // case 10
        public Shift? SearchShift(string shiftName)
        {
            return shifts.FirstOrDefault(
                e => e.ShiftName.Equals(
                    shiftName,
                    StringComparison.OrdinalIgnoreCase));
        }

        // case 11
        public Shift? SearchShiftById(int id)
        {
            return shifts.FirstOrDefault(
                e => e.Id == id);
        }

        // case 12
        public void EditEmployee(
            Employee employee,
            int newId,
            string newName,
            Department newDepartment)
        {
            employee.Id = newId;
            employee.Name = newName;
            employee.Department = newDepartment;
        }

        // case 13
        public void EditShift(
            Shift shift,
            int newId,
            string newShiftName,
            DateTime newShiftDate,
            DateTime newStartTime,
            DateTime newEndTime)
        {
            shift.Id = newId;
            shift.ShiftName = newShiftName;
            shift.ShiftDate = newShiftDate;
            shift.StartTime = newStartTime;
            shift.EndTime = newEndTime;
        }

        // case 14
        public void ClearEmployees()
        {
            employees.Clear();
        }

        // case 15
        public void ClearShifts() 
        { 
            shifts.Clear(); 
        }

        // case 16
        public void SaveEmployeesToJson()
        {
            string json = JsonSerializer.Serialize(employees,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                });

            File.WriteAllText(
                "employees.json",
                json);

            Console.WriteLine("Employees saved successfully.");
        }

        // case 17
        public void SaveShiftsToJson()
        {
            string json = JsonSerializer.Serialize(shifts,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                });

            File.WriteAllText(
                "shifts.json",
                json);

            Console.WriteLine("Shifts saved successfully.");
        }

        // case 18
        public void LoadEmployeesFromJson()
        {
            if (!File.Exists("employees.json"))
            {
                Console.WriteLine("No saved employee file found.");
                return;
            }

            string json = File.ReadAllText("employees.json");

            employees = JsonSerializer.Deserialize<List<Employee>>(json)
                ?? new List<Employee>();

            Console.WriteLine("Employees loaded successfully.");
        }

        // case 19
        public void LoadShiftsFromJson()
        {
            if (!File.Exists("shifts.json"))
            {
                Console.WriteLine("No saved shifts file found.");
                return;
            }

            string json = File.ReadAllText("shifts.json");

            shifts = JsonSerializer.Deserialize<List<Shift>>(json)
                ?? new List<Shift>();

            Console.WriteLine("Shifts loaded successfully.");
        }
    }
}
