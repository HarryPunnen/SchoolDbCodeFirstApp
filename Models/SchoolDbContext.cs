using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolDbCodeFirstApp.Models
{
    internal class SchoolDbContext : DbContext
    {
        public string _ConStr;
        public SchoolDbContext() { }
        public SchoolDbContext(string constr) 
        {
            _ConStr = constr;
        }
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
       : base(options)
        {
        }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // => optionsBuilder.UseSqlServer("server=dell-inspiron\\sqlexpress ;Database=SchoolDb; Integrated Security=True;  Trusted_Connection=True; TrustServerCertificate=True;");
        {
            if (!optionsBuilder.IsConfigured)
                //optionsBuilder.UseSqlServer("server=dell-inspiron\\sqlexpress ;Database=SchoolDb; Integrated Security=True;  Trusted_Connection=True; TrustServerCertificate=True;");
                optionsBuilder.UseSqlServer(_ConStr);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Grade>(entity =>
            {
                entity.HasKey(e => e.GradeId).HasName("PK__Grade");

                entity.ToTable("grades", "School");
            });
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId).HasName("PK__Student");

                entity.ToTable("students", "School");
                entity.HasOne(s => s.grade).WithMany(g => g.Students)
                .HasForeignKey(s => s.GradeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__grades_students");
            });
        }
    }

}
