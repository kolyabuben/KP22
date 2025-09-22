using System;

class Program
{
    static void Main()
    {
        
        double K = 40e6; 
        double M = 4;    
        double Q = K * M;
        Console.WriteLine("Відповідь: " + (Q / 1e6) + " МДж");
        Console.ReadKey();
    }
}
