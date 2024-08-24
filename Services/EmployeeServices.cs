using API_Project.Models;
using System.Security.Cryptography.X509Certificates;

namespace API_Project.Services
{
    public class EmployeeServices
    {
        static List<Employee> EmployeesList { get; }
        static int nextid = 4;

        static EmployeeServices() {
            EmployeesList = new List<Employee>()
        {
            new Employee{Id=1,Name="Ali",Tiltle="Developer",Salary=7000},
            new Employee{Id=2,Name="Mohammed",Tiltle="Engnering",Salary=7000},
            new Employee{Id=3,Name="Mahdy",Tiltle="Dr",Salary=9000},
        };

           
        }
        public static List<Employee> GetAll()
        {
            return EmployeesList;
        }

        public static Employee Get(int id)
        {
            return EmployeesList.FirstOrDefault(u=>u.Id==id);
        }
        public static void Add(Employee employee) {
        employee.Id = nextid++;
        EmployeesList.Add(employee);
        }

        public static void Update(Employee employee) { 

        var index = EmployeesList.FindIndex(p=>p.Id == employee.Id);
            if (index == -1)
            {
                return;
            }
            else
            {
                EmployeesList[index] = employee;
            }
        }

        public static void Delete(int id)
        {
            var employee = EmployeesList.FirstOrDefault(u=> u.Id == id);
            if (employee == null)
            {
                return;

            }else { 
                EmployeesList.Remove(employee); 
            }
            
        }


    }
}
