namespace StudentResults.Core;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Mark { get; set; }

    public string GetResult()
    {
        return Mark >= 50 ? "Pass" : "Fail";
    }
}
