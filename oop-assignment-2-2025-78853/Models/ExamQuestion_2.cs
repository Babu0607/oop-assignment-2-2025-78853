using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace oop_assignment_2_2025_78853.Models;

public abstract class ExamQuestion2
{
    public static void Run()
    {
        
        Console.WriteLine("Exam Question2 - A executed.");
        Console.WriteLine(Divide(10, 2));
        Console.WriteLine(Divide(10, 0)); 
        Console.WriteLine(new string('*', 40));
        
        
        Console.WriteLine("Exam Question2 - B executed.");
        Console.WriteLine(ParseNumber("123"));
        Console.WriteLine(ParseNumber("abc"));
        Console.WriteLine(new string('*', 40));
        
        Console.WriteLine("Exam Question2 - C executed.");
        Console.WriteLine(RegisterUser(25));
        Console.WriteLine(RegisterUser(15));
        Console.WriteLine(new string('*', 40));
    }

    // 2A
    public static string Divide(int a, int b)
    {
        try
        {
            int result = a / b;
            return result.ToString();

        }
        catch (DivideByZeroException)
        {
            return "Cannot divide by 0";
        }
        
    }
    
    // 2B

    public static string ParseNumber(string input)
    {
        try
        {
            int number = int.Parse(input);
            return number.ToString();

        }
        catch (FormatException)
        {
            return "Cannot parse number";
        }
    }
    
    
    // 2C

    public static string RegisterUser(int age)
    {
        try
        {
            if (age < 18)
                throw new ArgumentOutOfRangeException();
            return "Registration successful.";
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ex.Message;
        }
    }
}

