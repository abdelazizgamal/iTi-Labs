using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab01
{
    internal class UserBusinessLayer
    {
        //public static List<Student> data = Repository.GetStudent();

        public static List<Student> FindStudentsSorted(string method, string way, List<Student> data) 
        {
            switch (way)
            {
                case "ASC":
                    switch (method)
                    {
                        case "Id":
                            return data.OrderBy(s => s.Id).ToList();
                        case "FirstName":
                            return data.OrderBy(s => s.FirstName).ToList();
                        case "LastName":
                            return data.OrderBy(s => s.LastName).ToList();
                        case "Age":
                            return data.OrderBy(s => s.Age).ToList();
                        case "Salary":
                            return data.OrderBy(s => s.Salary).ToList();
                        case "TrackId":
                            return data.OrderBy(s => s.TrackId).ToList();
                        default:
                            return new List<Student>();
                    }
                    
                case "DESC":
                    switch (method)
                    {
                        case "Id":
                            return data.OrderByDescending(s => s.Id).ToList();
                        case "FirstName":
                            return data.OrderByDescending(s => s.FirstName).ToList();
                        case "LastName":
                            return data.OrderByDescending(s => s.LastName).ToList();
                        case "Age":
                            return data.OrderByDescending(s => s.Age).ToList();
                        case "Salary":
                            return data.OrderByDescending(s => s.Salary).ToList();
                        case "TrackId":
                            return data.OrderByDescending(s => s.TrackId).ToList();
                        default:
                            return new List<Student>();
                    } 
                    default:
                        return new List<Student>();
            }

        }
    }
}
