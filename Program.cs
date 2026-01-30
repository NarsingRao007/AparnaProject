// This is your first C# 14 / .NET 10 "Aparna" project
using System;

string buildingName = "Aparna High-Rise";
int floorsCompleted = 10; // Let's say it's at 10 floors now

Console.WriteLine($"--- {buildingName} Project Status ---");
Console.WriteLine($"Current Date: {DateTime.Now:dd-MMM-yyyy}");
Console.WriteLine($"Current Status: Constructing floor {floorsCompleted}...");

// A simple AI-style logic check
if (floorsCompleted < 30)
{
    Console.WriteLine("Advice: Keep building! The view gets better at the top.");
}
else
{
    Console.WriteLine("Advice: Almost at the penthouse level!");
}

Console.WriteLine("---------------------------------------");