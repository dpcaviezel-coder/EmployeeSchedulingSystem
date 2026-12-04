using System;
using System.ComponentModel.Design;
using System.IO;

namespace EmployeeSchedulingSystem
{
    class Program
    {
        static void Main()
        {
            ScheduleManager manager = new();

            Employee employee = new(111, "Reinan Tatsuki", Department.InformationTechnology);
            manager.AddEmployee(employee);

            Employee employee1 = new(222, "Eisley Grey", Department.HumanResources);
            manager.AddEmployee(employee1);

            Employee employee2 = new(333, "Haisley Rienhart", Department.Management);
            manager.AddEmployee(employee2);

            Shift shift1 = new(
                100,
                "Morning Shift",
                new DateTime(2026, 12, 2),
                new DateTime(2026, 12, 2, 9, 0, 0),
                new DateTime(2026, 12, 2, 17, 0, 0));

            manager.AddShift(shift1);

            Shift shift2 = new(
                101,
                "Day Shift",
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 1, 12, 0, 0),
                new DateTime(2026, 12, 1, 20, 0, 0));

            manager.AddShift(shift2);

            Shift shift3 = new(
                102,
                "Night Shift",
                new DateTime(2026, 12, 1),
                new DateTime(2026, 12, 1, 21, 0, 0),
                new DateTime(2026, 12, 2, 5, 0, 0));

            manager.AddShift(shift3);

            manager.AssignEmployeeToShift(employee, shift1);
            manager.AssignEmployeeToShift(employee1, shift2);
            manager.AssignEmployeeToShift(employee2, shift3);

            bool running = true;

            while (running)
            {
                Console.WriteLine("Welcome to the Employee Scheduling System!\n");
                Console.WriteLine("==== Make a selection ====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Remove Employee");
                Console.WriteLine("3. Add Shift");
                Console.WriteLine("4. Remove Shift");
                Console.WriteLine("5. Assign Employee to Shift");
                Console.WriteLine("6. View All Employees");
                Console.WriteLine("7. View All Shifts");
                Console.WriteLine("8. Search Employee by Name");
                Console.WriteLine("9. Search Employee by ID");
                Console.WriteLine("10. Search Shift by Name");
                Console.WriteLine("11. Search Shift by ID");
                Console.WriteLine("12. Edit Employees");
                Console.WriteLine("13. Edit Shifts");
                Console.WriteLine("14. Clear All Employees");
                Console.WriteLine("15. Clear All Shifts");
                Console.WriteLine("16. Save Employees to JSON File");
                Console.WriteLine("17. Save Shifts to JSON File");
                Console.WriteLine("18 Load Employees to JSON File");
                Console.WriteLine("19. Load Shifts to JSON File");
                Console.WriteLine("20. Exit Program");
                Console.WriteLine("==========================\n");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        {
                            Console.Write("Enter Employee ID: ");

                            if (!int.TryParse(Console.ReadLine(), out int enterId))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                break;
                            }

                            Console.Write("Enter Employee's Name: ");
                            string enterName = Console.ReadLine() ?? string.Empty;

                            if (string.IsNullOrWhiteSpace(enterName))
                            {
                                Console.WriteLine("Cannot leave Employee's Name blank. Please enter a Name.");
                                break;
                            }

                            Console.Write("Enter Department: ");
                            string departmentInput = Console.ReadLine() ?? string.Empty;

                            if (!Enum.TryParse(
                                    departmentInput,
                                    ignoreCase: true,
                                    out Department department))
                            {
                                Console.WriteLine("Invalid department.");
                                break;
                            }

                            Employee newEmployee = new(enterId, enterName, department);
                            manager.AddEmployee(newEmployee);

                            Console.WriteLine("Employee added successfully.");
                            break;
                        }

                    case 2:
                        {
                            Console.Write("Enter the Name or ID of Employee you wish to Remove: ");
                            string input = Console.ReadLine() ?? string.Empty;

                            Employee? employeeToRemove = int.TryParse(input, out int employeeId)
                                ? manager.GetEmployeeById(employeeId)
                                : manager.SearchEmployee(input);

                            if (employeeToRemove != null)
                            {
                                manager.RemoveEmployee(employeeToRemove);
                                Console.WriteLine("Employee removed successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Employee not found.");
                            }

                            break;
                        }

                    case 3:
                        {
                            Console.Write("Enter the Shift ID Number: ");

                            if (!int.TryParse(Console.ReadLine(), out int shiftId))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                break;
                            }

                            Console.Write("Enter the Shift Name: ");
                            string shiftName = Console.ReadLine() ?? string.Empty;

                            if (string.IsNullOrWhiteSpace(shiftName))
                            {
                                Console.WriteLine("Cannot leave the Shift Name blank. Please enter a Name.");
                                break;
                            }

                            Console.Write("Enter a valid Date for Shift (yyyy-MM-dd): ");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime shiftDate))
                            {
                                Console.WriteLine("Invalid date.");
                                break;
                            }

                            Console.Write("Enter Start Time: ");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime shiftStart))
                            {
                                Console.WriteLine("Invalid start time.");
                                break;
                            }

                            Console.Write("Enter End Time: ");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime shiftEnd))
                            {
                                Console.WriteLine("Invalid end time.");
                                break;
                            }

                            Shift newShift = new(
                                shiftId,
                                shiftName,
                                shiftDate,
                                shiftStart,
                                shiftEnd);

                            manager.AddShift(newShift);
                            Console.WriteLine("Shift added successfully.");
                            break;
                        }

                    case 4:
                        {
                            Console.Write("Enter Shift Name or Shift ID to Remove Shift: ");
                            string input = Console.ReadLine() ?? string.Empty;

                            
                            Shift? shiftToRemove = manager.SearchShift(input);

                            if (shiftToRemove != null)
                            {
                                manager.RemoveShift(shiftToRemove);
                                Console.WriteLine("Shift removed successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Shift not found.");
                            }

                            break;
                        }

                    case 5:
                        {
                            Console.Write("Enter the Name or ID of the Employee to Assign: ");
                            string employeeInput = Console.ReadLine() ?? string.Empty;

                            Employee? assignEmployee = int.TryParse(
                                employeeInput,
                                out int employeeId)
                                ? manager.GetEmployeeById(employeeId)
                                : manager.SearchEmployee(employeeInput);

                            if (assignEmployee == null)
                            {
                                Console.WriteLine("Employee not found.");
                                break;
                            }

                            Console.Write("Enter the Shift Name or Shift ID to Assign: ");
                            string shiftInput = Console.ReadLine() ?? string.Empty;
                            Shift? assignShift = manager.SearchShift(shiftInput);

                            if (assignShift == null)
                            {
                                Console.WriteLine("Shift not found.");
                                break;
                            }

                            manager.AssignEmployeeToShift(assignEmployee, assignShift);
                            Console.WriteLine("Employee assigned to shift successfully.");
                            break;
                        }

                    case 6:
                        manager.ViewEmployees();
                        break;

                    case 7:
                        manager.ViewShifts();
                        break;

                    
                    case 8:
                        Console.Write("Enter the name of the employee you are searching for:");
                        string searchName = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(searchName))
                        {
                            Console.WriteLine("You cannot leave the search empty. Please try again.");
                            continue;
                        }
                        Employee? foundEmployee = manager.SearchEmployee(searchName);
                        if (foundEmployee != null)
                        {
                            Console.WriteLine($"Employee found: ID={foundEmployee.Id}, " +
                                $"Name={foundEmployee.Name}, " +
                                $"Department={foundEmployee.Department}");
                        }
                        else
                        {
                            Console.WriteLine("Employee not found.");
                        }
                        break;
                     
                    case 9:
                        Console.Write("Enter the ID number of the employee you are searching for:");
                        string searchIdInput = Console.ReadLine() ?? string.Empty;
                        if (!int.TryParse(searchIdInput, out int searchID))
                        {
                            Console.WriteLine("Invalid input. Please try again.");
                            continue;
                        }
                        Employee? foundEmployeeID = manager.GetEmployeeById(searchID);
                        if (foundEmployeeID != null)
                        {
                            Console.WriteLine($"Employee found: ID={foundEmployeeID.Id}, " +
                                $"Name={foundEmployeeID.Name}, " +
                                $"Department={foundEmployeeID.Department}");
                        }
                        else
                        {
                            Console.WriteLine("Employee not found.");
                        }
                        break;

                    case 10:
                        Console.Write("Enter the shift name you are searching for:");
                        string searchShift = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(searchShift))
                        {
                            Console.WriteLine("You cannot leave the search empty. Please try again.");
                            continue;
                        }
                        Shift? foundShift = manager.SearchShift(searchShift);
                        if (foundShift != null)
                        {
                            Console.WriteLine($"Employee found: ID={foundShift.Id}, " +
                                $"Shift Name={foundShift.ShiftName}, " +
                                $"Shift Date={foundShift.ShiftDate}, " +
                                $"Shift Start={foundShift.StartTime}, " +
                                $"Shift End={foundShift.EndTime}");
                        }
                        else
                        {
                            Console.WriteLine("Shift not found.");
                        }
                        break;

                    case 11:
                        Console.Write("Enter the ID number of the shift you are searching for:");
                        string shiftIdInput = Console.ReadLine() ?? string.Empty;
                        if (!int.TryParse(shiftIdInput, out int shiftID))
                        {
                            Console.WriteLine("Invalid input. Please try again.");
                            continue;
                        }
                        Shift? foundShiftID = manager.SearchShiftById(shiftID);
                        if (foundShiftID != null)
                        {
                            Console.WriteLine(
                                $"Shift found: ID={foundShiftID.Id}");
                            Console.WriteLine(
                                $"Name={foundShiftID.ShiftName}");
                            Console.WriteLine(
                                $"Shift Date={foundShiftID.ShiftDate}");
                            Console.WriteLine(
                                $"Start Time={foundShiftID.StartTime}");
                            Console.WriteLine(
                                $"End Time={foundShiftID.EndTime}");
                        }
                        else
                        {
                            Console.WriteLine("Shift not found.");
                        }
                        break;

                    case 12:

                        Console.WriteLine(
                            "Enter the Employee ID you wish to edit:");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int searchEmployeeId))
                        {
                            Console.WriteLine("Invalid ID. Please try again ");
                            continue;
                        }

                        Employee? employeeToEdit =
                            manager.GetEmployeeById(searchEmployeeId);

                        if (employeeToEdit == null)
                        {
                            Console.WriteLine(
                                "Employee not found. Please try again");
                            continue;
                        }

                        Console.WriteLine(
                            $"Current Name: {employeeToEdit.Name}");

                        Console.Write(
                            "Enter New Employee ID: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int newId))
                        {
                            Console.WriteLine("Invalid ID. Please try again");
                            continue;
                        }

                        Console.Write(
                            "Enter New Employee Name: ");

                        string newName =
                            Console.ReadLine() ?? "";

                        Console.WriteLine(
                            "Select Department:");

                        foreach (var departmentValue in
                                 Enum.GetValues(typeof(Department)))
                        {
                            Console.WriteLine(
                                $"{(int)departmentValue}. {departmentValue}");
                        }

                        string changeDepartmentInput =
                            Console.ReadLine() ?? "";

                        if (!int.TryParse(
                            changeDepartmentInput,
                            out int departmentNumber) ||
                            !Enum.IsDefined(
                                typeof(Department),
                                departmentNumber))
                        {
                            Console.WriteLine(
                                "Invalid Department. Please try again");
                            continue;
                        }

                        Department newDepartment =
                            (Department)departmentNumber;

                        manager.EditEmployee(
                            employeeToEdit,
                            newId,
                            newName,
                            newDepartment);

                        Console.WriteLine(
                            "Employee updated successfully.");

                        break;


                    case 13:
                        Console.WriteLine(
                            "Enter the Shift ID you wish to edit:");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int searchShiftId))
                        {
                            Console.WriteLine("Invalid ID. Please try again ");
                            continue;
                        }

                        Shift? shift =
                            manager.SearchShiftById(searchShiftId);

                        if (shift == null)
                        {
                            Console.WriteLine(
                                "Shift not found. Please try again");
                            continue;
                        }

                        Console.WriteLine(
                            $"Current Name: {shift.ShiftName}");

                        Console.Write(
                            "Enter New Shift ID: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int newShiftId))
                        {
                            Console.WriteLine("Invalid ID. Please try again");
                            continue;
                        }

                        Console.Write(
                            "Enter New Shift Name: ");

                        string newShiftName =
                            Console.ReadLine() ?? "";

                        Console.WriteLine(
                            "Select Date: (enter in this format: yyyy, MM, dd)");

                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime newShiftDate))
                        {
                            Console.WriteLine("Invalid input. Please try again");
                            continue;
                        }

                        Console.WriteLine(
                            "Select Start Time: (enter in this format: yyyy, MM, dd, hh, mm, ss)");

                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime newStartTime))
                        {
                            Console.WriteLine("Invalid input. Please try again");
                            continue;
                        }

                        Console.WriteLine(
                            "Select End Time: (enter in this format: (yyyy, MM, dd, hh, mm, ss)");

                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime newEndTime))
                        {
                            Console.WriteLine("Invalid input. Please try again");
                            continue;
                        }


                            manager.EditShift(
                                shift,
                                newShiftId,
                                newShiftName,
                                newShiftDate,
                                newStartTime,
                                newEndTime);

                        Console.WriteLine(
                            "Shift updated successfully.");

                        break;

                    case 14:
                        manager.ClearEmployees();
                        break;

                    case 15:
                        manager.ClearShifts();
                        break;

                    case 16:
                        manager.SaveEmployeesToJson();
                        break;

                    case 17:
                        manager.SaveShiftsToJson();
                        break;

                    case 18:
                        manager.LoadEmployeesFromJson();
                        break;

                    case 19:
                        manager.LoadShiftsFromJson();
                        break;


                    case 20:
                        running = false;
                        Console.WriteLine("Exiting program.");
                        break;

                    default:
                        Console.WriteLine("This option is not implemented yet.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}