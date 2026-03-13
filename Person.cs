using System;

namespace day_1;

class Person
{
    public string FirstName;
    public string LastName;
    public int Age;

    public Person(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    public string GetInfo()
    {
        return "FirstName: " + FirstName + "\nLastName: " + LastName + "\nAge: " + Age;
    }
}
