using StudentResults.Core;



Console.WriteLine("===== STUDENT RESULTS =====");

Console.Write("Enter Student ID: ");
int id = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Student Name: ");
string name = Console.ReadLine() ?? "";

Console.Write("Enter Student Mark: ");
int mark = Convert.ToInt32(Console.ReadLine());

Student student = new Student
{
    Id = id,
    Name = name,
    Mark = mark
};

Console.WriteLine("\n===== RESULT =====");
Console.WriteLine("Student ID: " + student.Id);
Console.WriteLine("Student Name: " + student.Name);
Console.WriteLine("Mark: " + student.Mark);
Console.WriteLine("Result: " + student.GetResult());
