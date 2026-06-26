



    public class Employee
{
    int Id { get; set; }
     
    string Name { get; set; }
    int salary { get; set; }
    static void Main()
    {
        List<Employee> employees = new List<Employee>
            {
                new Employee{ Id=22,Name="siyad",salary=55000},
                new Employee{ Id=14,Name="hisham",salary=52000},
                new Employee{ Id=10,Name="indran",salary=45000},
                new Employee{Id=7,Name="ajmal",salary=440000}
            };
        Employee highestpaid = employees[0];
        foreach (Employee employee in employees)
        {
            if (employee.salary > highestpaid.salary)
            {
                highestpaid = employee;
            }
        }
        Console.WriteLine("highest paid employee:");
        Console.WriteLine("id=" + highestpaid.Id);
        Console.WriteLine("name=" + highestpaid.Name);
        Console.WriteLine("salary=" + highestpaid.salary);
    }
}


    


