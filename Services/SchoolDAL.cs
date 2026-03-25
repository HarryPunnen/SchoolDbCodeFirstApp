
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolDbCodeFirstApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolDbCodeFirstApp.Services
{
    internal class SchoolDAL
    {
        public string _ConStr;
        public SchoolDbContext Context;
        public SchoolDAL()
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            _ConStr = config.GetConnectionString("SchoolCon");
            Context = new SchoolDbContext(_ConStr);
        }

        public int AddStudent(Student std)
        {
            Context.Students.Add(std);
            int result = Context.SaveChanges();
            return result;
        }

        public void DisplayStudents()
        {
            foreach (Student std in Context.Students)
                Console.WriteLine($"Student Id: {std.StudentId}, Name:{std.Name}");
        }

        public int UpdateStudent(Student std)
        {
            Context.Students.Update(std);
            // OR
            Context.Students.Entry(std).State = EntityState.Modified;        // manually set state

            int result = Context.SaveChanges();
            return result;
        }

        public Student GetStudentById(int stdId)
        {
            return Context.Students.FirstOrDefault(s => s.StudentId == stdId);
        }

        public int DeleteStudent(Student std)
        {
            //Context.Students.Remove(std);
            // OR
            Context.Students.Entry(std).State = EntityState.Deleted;        // manually set state

            int result = Context.SaveChanges();
            return result;
        }
    }
}
