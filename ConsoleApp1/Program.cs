using System;

const double pricePerSmall = 25.0;
const double pricePerLarge = 35.0;
const double taxRate = 0.06;

Console.WriteLine("Estimate for carpet cleaning service");

Console.Write("Number of small carpets: ");
int smallCarpets = int.Parse(Console.ReadLine());

Console.Write("Number of large carpets: ");
int largeCarpets = int.Parse(Console.ReadLine());

Console.WriteLine($"Price per small carpet : ${pricePerSmall}");
Console.WriteLine($"Price per large carpet : ${pricePerLarge}");

double cost = (smallCarpets * pricePerSmall) + (largeCarpets * pricePerLarge);
double tax = cost * taxRate;
double totalEstimate = cost + tax;

Console.WriteLine($"Cost : ${cost}");
Console.WriteLine($"Tax: ${tax}");
Console.WriteLine("=====================================================");
Console.WriteLine($"Total estimate: ${totalEstimate}");
Console.WriteLine("This estimate is valid for 30 days");
