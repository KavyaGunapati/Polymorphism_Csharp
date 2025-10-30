class Employee
{
    public virtual void CalculateSalary()
    {
        Console.WriteLine("Base salary calculation");
    }
}

class Manager : Employee
{
    public override void CalculateSalary()
    {
        Console.WriteLine("Manager salary with bonus");
    }
}

class Developer : Employee
{
    public override void CalculateSalary()
    {
        Console.WriteLine("Developer salary with overtime");
    }
}

class Program
{
    static void Main()
    {
        Employee e1 = new Manager();
        Employee e2 = new Developer();

        e1.CalculateSalary(); // Manager salary with bonus
        e2.CalculateSalary(); // Developer salary with overtime
    }
}