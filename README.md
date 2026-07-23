using System;

int X = 10;
int Y = 20;

// Currency Format Specifier (:C)
Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");

// Percentage Format Specifier (:P) - Additional Example
double rate = 0.75;
Console.WriteLine($"Percentage Example: {rate:P}");
