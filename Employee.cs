using System;

namespace day_1;

class Employee
{
    public string FirstName;
    public string LastName;
    public int Age;
    public string Position;
    private decimal salary;

    public Employee(string firstName, string lastName, int age, string position)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        Position = position;
    }

    public void SetSalary(decimal salary)
    {
        this.salary = salary;
    }

    public decimal GetSalary()
    {
        return salary;
    }

    public string GetInfo()
    {
        return "FirstName: " + FirstName + "\nLastName: " + LastName + "\nAge: " + Age + "\nPosition: " + Position + "\nSalary: " + salary;
    }
}