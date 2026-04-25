using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab01
{
    internal class Student
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public int TrackId { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {FirstName} {LastName}, Age: {Age}, Salary: {Salary}, TrackId: {TrackId}";
        }
        /*------------------------------------------------------------------*/
    }
}
