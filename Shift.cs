namespace EmployeeSchedulingSystem
{
    public class Shift
    {
        public int Id { get; set; }
        public string ShiftName { get; set; }
        public DateTime ShiftDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public List<Employee> Employees { get; set; } = new();

        public Shift(
            int id, 
            string shiftName,
            DateTime shiftDate, 
            DateTime startTime, 
            DateTime endTime
            )
        {
            Id = id;
            ShiftName = shiftName;
            ShiftDate = shiftDate;
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
