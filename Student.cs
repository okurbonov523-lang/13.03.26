using System;

namespace day_1;

class Student
{
    public string Name;
    public int GradeLevel;
    public int[] TestScores;

    public Student(string name, int gradeLevel, int[] testScores)
    {
        Name = name;
        GradeLevel = gradeLevel;
        TestScores = testScores;
    }

    public double GetAverage()
    {
        int sum = 0;
        for (int i = 0; i < TestScores.Length; i++)
        {
            sum += TestScores[i];
        }
        return (double)sum / TestScores.Length;
    }
}