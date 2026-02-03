// This is my first program

using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the number guessing game");
        Random random = new Random();
        int a = random.Next(1,101);
        int b = 0;
        while (a != b){
            
            b = int.Parse(Console.ReadLine());
            
            if (a > b){
                
                Console.WriteLine("Higher");
                
            }
            
            else if (a < b){
                
                Console.WriteLine("Lower");
                
            }
            
            else{
                
                Console.WriteLine("Great");
                
            }
            
            
            
            
            
            
        }
    }
}
