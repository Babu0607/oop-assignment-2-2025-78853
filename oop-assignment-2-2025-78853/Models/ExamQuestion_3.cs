using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;


namespace oop_assignment_2_2025_78853.Models;

public class ExamQuestion_3
{
    public static void Run()
    {
        // Console.WriteLine(new string('*', 40));
        
        Console.WriteLine("Exam Question3 -  executed.");
        
        var products = new List<(string Name, List<int> Ratings)>
        {
            ("Laptop",new List<int> { 5,4,4,5,3 }),
            ("Headphones", new List<int> { 4,3,5 }),
            ("Keyboard",new List<int> { 5,5,5,4 }),
            ("Mouse",new List<int> { 3,3,4}),
            ("Tablet", new List<int> ())
        };

        string bestProduct = ""; 
        int bestRating = 0;

        foreach (var product in products)
        {
            if (product.Ratings.Count == 0)
            {
                Console.WriteLine($"{product.Name} doesn't have any ratings");
                continue;
            }
            
            double avg =  product.Ratings.Average();
            Console.WriteLine($"{product.Name} rating: {avg}");

            if (avg > bestRating)
            {
                bestRating = (int)avg;
                bestProduct = product.Name;
            }


            if (bestProduct != "")
            {
                Console.WriteLine($"The best product is {bestProduct} with ratings {bestRating}");
            }
            
        }
        
    }
}