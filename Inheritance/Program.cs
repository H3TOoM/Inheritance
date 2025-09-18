using Inheritance;

var employee = new Employee();
employee.Id = 1;
employee.Name = "Hatim Rajab";
employee.BirthDate = new DateOnly(1990, 1, 1);
employee.Salary = 60000;


Console.WriteLine("Employee : ");
Console.WriteLine($"Id: {employee.Id}");
Console.WriteLine($"Name: {employee.Name}");
Console.WriteLine($"BirthDate: {employee.BirthDate}");
Console.WriteLine($"Salary: {employee.Salary}");


Console.WriteLine("-------------------------------------------------");

var applicant = new Applicant();
applicant.Id = 1;
applicant.Name = "Jane Doe";
applicant.BirthDate = new DateOnly(1995, 5, 15);


Console.WriteLine("Applicant : ");
Console.WriteLine($"Id: {applicant.Id}");
Console.WriteLine($"Name: {applicant.Name}");
Console.WriteLine($"BirthDate: {applicant.BirthDate}");

