using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;

namespace oop_assignment_2_2025_78853.Models;

public class ExamQuestion_1
{
    public static void Run()
    {
        Console.WriteLine(new string('*', 40));
        Console.WriteLine("Exam Question1 - A executed.");
        IrishNumberTest();
        Console.WriteLine(new string('*', 40));
        
        Console.WriteLine("Exam Question1 - B executed.");
        IrishNumberDiscount();
        Console.WriteLine(new string('*', 40));
        // Console.WriteLine(GetDiscountPercentage, "Exam Question1 - B executed.");
    }
    
    // 2A
    public static bool ValidIrishNumberTest(string number)
    {
        //starting with 083, 085, 089
        string pattern = @"^(083|085|089)\d{7}";
        return Regex.IsMatch(number, pattern);
    }

    private static void IrishNumberTest()
    {
        string[] testNumbers = {
            
            "0831234567", //Expected Matches
            "0859876543",
            "0891122334",
            "0899988776",
            
            "0812345678", // Expected Non-Matches
            "083 1234567",
            "08312345678",
            
        };

        foreach (var number in testNumbers)
        {
            var Valid = ValidIrishNumberTest(number);
            Console.WriteLine($"{number}: {(Valid ? "Valid" : "InValid")}");
        }
        
        
    }
    
    // 2B
    public static int GetDiscountPercentage(string level)
    {
        return level switch
        {
            "Bronze" => 1,
            "Silver" => 5,
            "Gold" => 10,
            "Platinum" => 15,
            "Diamond" => 20,
            "Elite" => 25,
            "VIP" => 30,
            _ => 0 // no membership
        };
    }
    
    private static void IrishNumberDiscount()
    {
        string[] membership = {"Bronze", "Silver", "Gold", "Platinum", "Diamond", "Elite", "VIP", " "};

        foreach (var member in membership)
        {
            int discount = GetDiscountPercentage(member);
            Console.WriteLine($"{member}: {discount}");
        }
        
    }
    
    

}