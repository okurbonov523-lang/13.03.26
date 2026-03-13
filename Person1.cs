using System;

namespace day_1;

public class Person1
{
 public string FirstName = "";
    public string LastName = "";
    public int Age;
    public string Address = "";

    public string GetFullName()
    {
        return FirstName + " " + LastName;
    }

    public int GetBirthYear()
    {
        int currentYear = 2025;
        return currentYear - Age;
    }
}
