//Andrew Stein
//9/14/2023
//This program will allow employees to see their prospective raises

const double CdblRaisePercentage = .03;
decimal decEmployeeSalary1 = 0;
decimal decEmployeeSalary2 = 0;
decimal decEmployeeSalary3 = 0;

Console.Write("Enter Employee 1 Salary: ");
decEmployeeSalary1 = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Enter Employee 2 Salary: ");
decEmployeeSalary2 = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Enter Employee 3 Salary: ");
decEmployeeSalary3 = Convert.ToDecimal(Console.ReadLine());


decimal decRaiseAmount1 = decEmployeeSalary1 * (Decimal)CdblRaisePercentage + decEmployeeSalary1;
decimal decRaiseAmount2 = decEmployeeSalary2 * (Decimal)CdblRaisePercentage + decEmployeeSalary2;
decimal decRaiseAmount3 = decEmployeeSalary3 * (Decimal)CdblRaisePercentage + decEmployeeSalary3;

Console.WriteLine(decRaiseAmount1);
Console.WriteLine(decRaiseAmount2);
Console.WriteLine(decRaiseAmount3);