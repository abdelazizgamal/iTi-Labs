using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab01
{
    internal static class User_Ui
    {
        public static void SortUserComponent() {
            Console.WriteLine("Users sorting::");
            Console.WriteLine("=================================================\n");
            Console.WriteLine( "please select sorting option:");
            Array options = Enum.GetValues(typeof(SortOption));
            int sortingMethod = -1, sortingWay = -1;
            foreach (var item in options)
            {
                Console.WriteLine($"{(int)item}- {item}");
            }
            do
            {
                Console.Write("Enter sorting option: ");

            }while(!int.TryParse(Console.ReadLine(), out  sortingMethod) || sortingMethod < 0 || sortingMethod > options.Length - 1);
            

            Console.WriteLine( "please select sorting Way:");
            Console.WriteLine("1- ASC");
            Console.WriteLine("2- DESC");

            do
            {
                Console.Write("Enter sorting Way: ");

            } while (!int.TryParse(Console.ReadLine(), out  sortingWay) || sortingWay < 1 || sortingWay > 2);



            var list = UserBusinessLayer.FindStudentsSorted(((SortOption)sortingMethod).ToString(), sortingWay == 1 ? "ASC" : "DESC");
            
            Console.WriteLine("=================================================\n");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

        }   
    }
}
