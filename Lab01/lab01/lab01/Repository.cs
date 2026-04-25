namespace lab01
{
    internal class Repository
    {
        /*------------------------------------------------------------------*/
        public static List<Student> GetStudent()
        {
            return new List<Student>()
            {
                new Student(){ Id = 1, FirstName = "Ahmed", LastName = "Mohamed", Age = 22, Salary = 20000, TrackId = 1 },
                new Student(){ Id = 2, FirstName = "Sara", LastName = "Ali", Age = 24, Salary = 25000, TrackId = 2 },
                new Student(){ Id = 3, FirstName = "Omar", LastName = "Hassan", Age = 21, Salary = 18000, TrackId = 1 },
                new Student(){ Id = 4, FirstName = "Laila", LastName = "Youssef", Age = 23, Salary = 22000, TrackId = 3 },
                new Student(){ Id = 5, FirstName = "Youssef", LastName = "Kassem", Age = 25, Salary = 30000, TrackId = 2 },
                new Student(){ Id = 6, FirstName = "Mona", LastName = "Sayed", Age = 22, Salary = 21000, TrackId = 1 },
                new Student(){ Id = 7, FirstName = "Khaled", LastName = "Abdallah", Age = 24, Salary = 27000, TrackId = 3 },
                new Student(){ Id = 8, FirstName = "Nour", LastName = "Fahmy", Age = 21, Salary = 19000, TrackId = 2 },
                new Student(){ Id = 9, FirstName = "mohaned", LastName = "Fahmy", Age = 33, Salary = 19000, TrackId = 2 },
                new Student(){ Id = 10, FirstName = "ali", LastName = "khaled", Age = 21, Salary = 4000, TrackId = 8},



            };
        }
        /*------------------------------------------------------------------*/

        public static List<Track> GetTrack()
        {
            return new List<Track>()
            {
                new Track(){ TrackId = 1, TrackName = "Software Development" },
                new Track(){ TrackId = 2, TrackName = "Data Science" },
                new Track(){ TrackId = 3, TrackName = "Cyber Security" },
                new Track(){ TrackId = 8, TrackName = "Cloud Computing" },
            };
        }
        /*------------------------------------------------------------------*/

    }
}
