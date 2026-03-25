using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SchoolDbCodeFirstApp.Models
{
    internal class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; } = null!;
        public string RollNumber { get; set; } = null!;
        public int GradeId { get; set; }
        public virtual Grade grade { get; set; }

    }
}
