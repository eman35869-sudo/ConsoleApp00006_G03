using MathLibrary;
using ConsoleApp00006_G03.app;
//using ConsoleApp00006_G03.app
namespace ConsoleApp00006_G03
{


    internal class Program
    {

       
        static void Main(string[] args)
        {
            Student student = new Student();
            Console.WriteLine("please enter data of student");



string name;
            bool isvalid;
 do {
                Console.WriteLine("enter the name of the student");
                name = Console.ReadLine();
                isvalid = string.IsNullOrEmpty(name);//true or false 

            } while (isvalid );//trueيعني بيكمل عادي  

            student.Name = name;





            int age;
            do
            {
                Console.WriteLine("enter the age of student");
                isvalid = int.TryParse(Console.ReadLine(), out age);//true age  مناسب       

            } while (!isvalid);//false 
            
            student.Age = age;
            
           





            Gender gender;
            do
            {
                Console.WriteLine("enter Gender(male or female)");
                isvalid = Enum.TryParse<Gender>(Console.ReadLine(), true, out gender);

            } while (!isvalid);
            
            student.Gender = gender;
            Console.Clear();
            Console.WriteLine("student data is =>");
            Console.WriteLine($"Name:{student.Name}");
            Console.WriteLine($"Age:{student.Age}");
            Console.WriteLine($"Gender:{student.Gender}");

        }
    }
}
