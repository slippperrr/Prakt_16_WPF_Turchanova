using System;
using System.Collections.Generic;
using System.Text;

namespace Prakt_16_turchanova
{
    class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public Student() { }
        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }
    }
}
