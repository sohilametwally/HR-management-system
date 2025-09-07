namespace ConsoleApp33
{
    internal class Program
    {

        public static void AddEmployeeFlow(Admin admin)
        {
            Console.WriteLine("-----------Add New Employee-----------");
            Console.WriteLine("Enter ID:");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name:");
            string name = (Console.ReadLine());
            Console.WriteLine("Enter Department:");
            string department = (Console.ReadLine());
            Console.WriteLine("Enter Salary:");
            decimal salary = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter Type (Manager / intern / Developer");
            string type = Console.ReadLine().ToLower();
            Employee emp;
            if (type == "manager")
            {
                emp = new Manager();
                emp.Role = "Manager";
            }
            else if (type == "intern")
            {
                emp = new Intern();
                emp.Role = "Intern";
            }
            else if (type == "developer")
            {
                emp = new Developer();
                emp.Role = "Developer";
            }
            else
            {
                Console.WriteLine("Invalid Type");
                return;
            }
            emp.Name = name;
            emp.ID = id;
            emp.SetSalary(salary);
            emp.Department = department;
            admin.AddEmployee(emp);
            logger.log($"New Employee has been added : Name: {emp.Name} ,ID:{emp.ID},Role:{emp.Role}");


        }
        public static void viewlogfile()
        {
            try
            {
                string content = File.ReadAllText(logger.path);
                Console.WriteLine("---------System log----------");
                Console.WriteLine(content);
            }
            catch (Exception)
            {
                Console.WriteLine("log file not found");
            }
        }
        static void Main(string[] args)

        {
            PayRoll payroll = new PayRoll();
            List<Attendance> attendanceList = new List<Attendance>();
            List<LeaveMangement> requests = new List<LeaveMangement>();
            Admin admin = new Admin();

            while (true)
            {
              //  Console.Clear();
                Console.WriteLine("---------HR Manegement System---------");
                Console.WriteLine("1.Add Employee ");
                Console.WriteLine("2.Attendance (Check In/Check  Out) ");
                Console.WriteLine("3. PayRoll Calculation");
                Console.WriteLine("4.leave Request");
                Console.WriteLine("5. Approve or Reject pending leave request");
                Console.WriteLine("6.Show Log File");
                Console.WriteLine("7.Exit");
                Console.WriteLine("Enter a Choice");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    AddEmployeeFlow(admin);

                }
                else if (choice == "2")
                {
                    Console.WriteLine("Enter Employee ID");
                    int id = int.Parse(Console.ReadLine());
                    Attendance att = null;

                    foreach (var person in attendanceList)
                    {
                        if (person.ID == id)
                        {
                            att = person;
                            break;
                        }

                    }
                    if (att == null)
                    {
                        att = new Attendance();
                        att.ID = id;
                        attendanceList.Add(att);
                    }
                    Console.WriteLine("1.Check In ");
                    Console.WriteLine("2. Chech Out");
                    Console.WriteLine("Enter your Choice");
                    string num = (Console.ReadLine());
                    if (num == "1")
                    {
                        att.CheckIn();
                        logger.log($"Employee {att.ID} CheckedIn");


                    }
                    else if (num == "2")
                    {
                        att.CheckOut();
                        double hours = att.GetWorkHours();
                        Console.WriteLine($"You Worked For {hours:F2} hours");
                        logger.log($"Employee {att.ID} CheckedOut ,worked hours {hours:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice");
                    }

                }
                else if (choice == "3")
                {
                    Console.WriteLine("Enter Employee ID");
                    int id = int.Parse(Console.ReadLine());
                    Employee emp = admin.GetEmployeebyId(id);
                    if (emp == null)
                    {
                        Console.WriteLine("Employee not Found");
                        continue;
                    }
                    Attendance attendance = null;
                    foreach (var person in attendanceList)
                    {

                        if (person.ID == id)
                        {
                            attendance = person;
                            break;
                        }
                    }
                    if (attendance == null)
                    {
                        Console.WriteLine("No Attendance record Found For This Employee");
                        continue;
                    }
                    double hours = attendance.GetWorkHours();
                    int hoursInt = (int)Math.Round(hours);
                    decimal salary = payroll.CalculateSalary(emp, hoursInt);

                    Console.WriteLine($"the Salary for Employee {emp.Name} is {salary} EGP");

                }
                else if (choice == "4")
                {
                    Console.WriteLine("Enter Employee ID");
                    int id = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter The Number of Days ");
                    int days = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter The Reason For Leaving");
                    string reason = (Console.ReadLine());
                    LeaveMangement request = new LeaveMangement();
                    {
                        request.Reason = reason;
                        request.Days = days;
                        request.EmpID = id;
                        request.status = "Pending";
                        requests.Add(request);
                        logger.log($"Employee {request.EmpID} reuested a {request.Days} leave ,Reason {request.Reason}");
                    }
                }
                else if (choice == "5")
                {
                    Console.WriteLine("Enter your ID");
                    int id = int.Parse(Console.ReadLine());
                    Employee emp = admin.GetEmployeebyId(id);
                    if (!(emp is Manager))
                    {
                        Console.WriteLine("Access Denied ! only managers can access Leave Requests");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("---------Pending leave Request---------");
                        bool foundpending = false;
                        foreach (var x in requests)
                        {
                            if (x.status == "Pending")
                            {
                                foundpending = true;
                                Console.WriteLine($"Employee Id {x.EmpID} ,Days {x.Days} , Reason {x.Reason}");
                                Console.WriteLine("For Approving Enter A ,For Rejecting Enter R");
                                string reply = Console.ReadLine().ToLower();
                                if (reply == "a")
                                {
                                    x.status = "Aproved";
                                    Console.WriteLine("leave request Approved");
                                    logger.log($"Manager {emp.ID} Approved leave request for Employee {x.EmpID}");
                                }
                                else if (reply == "r")
                                {
                                    x.status = "Rejected";
                                    Console.WriteLine("leave request rejected");
                                    logger.log($"Manager {emp.ID} Rejected leave request for Employee {x.EmpID}");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Input");
                                }


                            }

                        }
                    }

                }
                else if (choice == "6")
                {
                    viewlogfile();
                }

                else if (choice == "7")
                {
                    Console.WriteLine("System Exited Successfully");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice ,Try Again");
                }

            }

        }


    }
}










