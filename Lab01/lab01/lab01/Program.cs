namespace lab01
{
    using static User_Ui;
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Repository
            var students = Repository.GetStudent();
            var tracks = Repository.GetTrack();
            //foreach (var item in students)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("--------------------------");
            //foreach (var item in tracks)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            
            #region LINQ
            //1-Display all Student using LINQ Query Expression.
            var q1 = from s in students
                     select s;
            Console.WriteLine("\n1-Display all Student using LINQ Query Expression.");
            foreach(var s in q1)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------");


            //2-Display all Student using LINQ Method Syntax [fluent syntax].
            Console.WriteLine("\n2-Display all Student using LINQ Method Syntax [fluent syntax].");
            var q2 = students.Select(s => s);
            foreach (var s in q2)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------");


            //3-Display all Students with Age > 30 using LINQ Query Expression.
            Console.WriteLine("\n3-Display all Students with Age > 30 using LINQ Query Expression.");
            var q3 = from s in students
                     where s.Age > 30
                     select s;
            foreach (var s in q3)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------\n");

            //4-Display all Students with Salary < 5000 using LINQ Method Syntax [fluent syntax].
            Console.WriteLine("\n4-Display all Students with Salary < 5000 using LINQ Method Syntax [fluent syntax].");
            var q4 = students.Where(s => s.Salary < 5000);
            foreach (var s in q4)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------");

            //5-Display all Students with TrackId =1 and salary > 4000 OrderBy Name descending using LINQ Query Expression.
            Console.WriteLine("\n5-Display all Students with TrackId =1 and salary > 4000 OrderBy Name descending using LINQ Query Expression.");
            var q5 = from s in students
                     where s.TrackId == 1 && s.Salary > 4000
                     orderby s.FirstName descending
                     select s;
            foreach (var s in q5)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------");

            //6-Display all Students with TrackId = 1 and first name Contains 'm' OrderBy Salary Ascending using LINQ Method Syntax [fluent syntax].
            Console.WriteLine("\n6-Display all Students with TrackId = 1 and first name Contains 'm' OrderBy Salary Ascending using LINQ Method Syntax [fluent syntax].");
            var q6 = students.Where(s => s.TrackId == 1 && s.FirstName.Contains("m")).OrderBy(s => s.Salary);
            foreach (var s in q6)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("--------------------------");

            //7-Find First Student with Salary more than 5000.
            Console.WriteLine("\n7-Find First Student with Salary more than 5000.");
            Console.WriteLine("\nUsing First():");
            try
            {
                var q7First = students.First(s => s.Salary > 5000);
                Console.WriteLine(q7First);
            }
            catch
            {
                Console.WriteLine("No student found with salary > 5000");
            }
            Console.WriteLine("\nUsing FirstOrDefault():");
            var q7FirstOrDefault = students.FirstOrDefault(s => s.Salary > 5000);
            if (q7FirstOrDefault != null)
                Console.WriteLine(q7FirstOrDefault);
            else
                Console.WriteLine("No student found with salary > 5000");
            Console.WriteLine("\nDifference: First() throws exception if no element found, FirstOrDefault() returns null.");
            Console.WriteLine("--------------------------");

            //8-Find Last Student in Track number 10.
            Console.WriteLine("\n8-Find Last Student in Track number 10.");
            Console.WriteLine("\nUsing Last():");
            try
            {
                var q8Last = students.Last(s => s.TrackId == 10);
                Console.WriteLine(q8Last);
            }
            catch
            {
                Console.WriteLine("No student found in Track 10");
            }
            Console.WriteLine("\nUsing LastOrDefault():");
            var q8LastOrDefault = students.LastOrDefault(s => s.TrackId == 10);
            if (q8LastOrDefault != null)
                Console.WriteLine(q8LastOrDefault);
            else
                Console.WriteLine("No student found in Track 10");
            Console.WriteLine("\nDifference: Last() throws exception if no element found, LastOrDefault() returns null.");
            Console.WriteLine("--------------------------");

            //9-Find Student with Age equal 25.
            Console.WriteLine("\n9-Find Student with Age equal 25.");
            Console.WriteLine("\nUsing Single():");
            try
            {
                var q9Single = students.Single(s => s.Age == 25);
                Console.WriteLine(q9Single);
            }
            catch
            {
                Console.WriteLine("Error: No student or more than one student with Age 25");
            }
            Console.WriteLine("\nUsing SingleOrDefault():");
            var q9SingleOrDefault = students.SingleOrDefault(s => s.Age == 25);
            if (q9SingleOrDefault != null)
                Console.WriteLine(q9SingleOrDefault);
            else
                Console.WriteLine("No student found with Age 25");
            Console.WriteLine("\nDifference: Single() throws exception if no element or more than one element found, SingleOrDefault() returns null if no element found but throws if more than one.");
            Console.WriteLine("--------------------------");

            //10-Find Student with TrackId equal 8.
            Console.WriteLine("\n10-Find Student with TrackId equal 8.");
            Console.WriteLine("\nUsing Single():");
            try
            {
                var q10Single = students.Single(s => s.TrackId == 8);
                Console.WriteLine(q10Single);
            }
            catch
            {
                Console.WriteLine("Error: No student or more than one student with TrackId 8");
            }
            Console.WriteLine("\nUsing SingleOrDefault():");
            var q10SingleOrDefault = students.SingleOrDefault(s => s.TrackId == 8);
            if (q10SingleOrDefault != null)
                Console.WriteLine(q10SingleOrDefault);
            else
                Console.WriteLine("No student found with TrackId 8");
            Console.WriteLine("\nDifference: Single() throws exception if no element or more than one element found, SingleOrDefault() returns null if no element found but throws if more than one.");
            Console.WriteLine("--------------------------");

            //11-Find Student in index 4.
            Console.WriteLine("\n11-Find Student in index 4.");
            var q11 = students.ElementAt(4);
            Console.WriteLine(q11);
            Console.WriteLine("--------------------------");


            #endregion

            
            #region Program


            SortUserComponent();
            #endregion

        }
    }
}
