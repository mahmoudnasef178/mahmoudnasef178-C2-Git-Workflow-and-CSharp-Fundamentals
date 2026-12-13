
// Employee Data
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;



//Validation


// Calculations

decimal netSales = grossSales - returnedProducts;

decimal targetAchievement = (netSales / monthlyTarget) * 100m;
decimal commissionRate;

if (targetAchievement < 50)
{
    commissionRate = 0m;
}
else if (targetAchievement < 100)
{
    commissionRate = 0.02m;
}
else if (targetAchievement < 150)
{
    commissionRate = 0.05m;
}
else
{
    commissionRate = 0.08m;
}

decimal originalCommission = netSales * commissionRate;

// Report
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Net Sales: {netSales}");
Console.WriteLine($"Target Achievement: {targetAchievement}%");
Console.WriteLine($"Original Commission: {originalCommission}");