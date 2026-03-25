// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using SchoolDbCodeFirstApp.Models;
using SchoolDbCodeFirstApp.Services;

Console.WriteLine("Hello, World!");
//WorkWithSchoolDb();
//DisplayGrades();
AddStudent();

static void WorkWithSchoolDb()
{
    int result = AddGrades();
    Console.WriteLine($"Added {result} records to Grade Table");
}

static int AddGrades()
{
    SchoolDbContext context = new SchoolDbContext();

    int recsAffected = 0;
    // Add some grade and student records 
    IList<Grade> grades = new List<Grade>();
    grades.Add(new Grade() { Description = "Grade 3", Section = "A" });
    grades.Add(new Grade() { Description = "Grade 3", Section = "B" });
    grades.Add(new Grade() { Description = "Grade 3", Section = "C" });

    context.Grades.AddRange(grades);
    recsAffected = context.SaveChanges();

    return recsAffected;
}

static void DisplayGrades()
{
    SchoolDbContext context = new SchoolDbContext();
    foreach (Grade grd in context.Grades)
        Console.WriteLine($"Grade Id: {grd.GradeId}, Section:{grd.Section}");
}

static void AddStudent()
{
    Student std = new Student();
    Console.WriteLine("Enter Daata for a new Student:\nStudent Name:");
    std.Name = Console.ReadLine();
    Console.WriteLine("Enter Roll number:");
    std.RollNumber = Console.ReadLine();
    Console.WriteLine("Enter Grade Id:");   // Display grade Ids here or Grade names
    std.GradeId = Convert.ToInt32(Console.ReadLine());
    SchoolDAL sDal = new SchoolDAL();
    int recAdded =  sDal.AddStudent(std);
    if (recAdded > 0)
        Console.WriteLine($"{recAdded} record added successfully");
    else
        Console.WriteLine("Something went wrong during adding student record");
}

static void UpdateStudent()
{
    Console.WriteLine("Enter Student Id, to be modified:");
    int stdId = Convert.ToInt32(Console.ReadLine());
    SchoolDAL sDal = new SchoolDAL();
    Student std = sDal.GetStudentById(stdId);
    if (std != null)
        Console.WriteLine($"Student Id: {std.StudentId}, Name:{std.Name}");
    else
    {
        Console.WriteLine("No record found");
        return;
    }

    Console.WriteLine("Enter New data:\nStudent Name:");
    std.Name = Console.ReadLine();
    Console.WriteLine("Enter Roll number:");
    std.RollNumber = Console.ReadLine();
    Console.WriteLine("Enter Grade Id:");   // Display grade Ids here or Grade names
    std.GradeId = Convert.ToInt32(Console.ReadLine());

    int recUpdated = sDal.UpdateStudent(std);
    if (recUpdated > 0)
        Console.WriteLine($"{recUpdated} record updated successfully");
    else
        Console.WriteLine("Something went wrong during updating student record");
}

static void DeleteStudent()
{
    Console.WriteLine("Enter Student Id, to be modified:");
    int stdId = Convert.ToInt32(Console.ReadLine());
    SchoolDAL sDal = new SchoolDAL();
    Student std = sDal.GetStudentById(stdId);
    if (std != null)
        Console.WriteLine($"Student Id: {std.StudentId}, Name:{std.Name}");
    else
    {
        Console.WriteLine("No record found");
        return;
    }

    Console.WriteLine("Do you want to delete this record Y/N");
    char choice = Convert.ToChar(Console.Read());
    if (choice == 'y' || choice == 'Y')
    {
        int result = sDal.DeleteStudent(std);
        if (result > 0)
            Console.WriteLine("Successfully deleted");
        else
            Console.WriteLine("Sorry something went wrong");
    }
}
