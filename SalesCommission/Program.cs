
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

// Report
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Net Sales: {netSales}");