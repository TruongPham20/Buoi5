using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public double Grade { get; set; }

        public int ClassId { get; set; }
        public Class? Class { get; set; }
    }
    public class Class
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public List<Student> Students { get; set; }
    }
}
