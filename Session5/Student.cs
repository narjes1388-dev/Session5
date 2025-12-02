using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5
{
    public class Student : Person
    {
        //public Student() : base("", "")
        //{

        //}
        public string StudentCode { get; set; }

        void Insert()
        {
            DisplayFullName();
            NationalCode = "123456789";
        }
    }
}
