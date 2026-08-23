using System;
namespace StudentAdmissionManagement {

    class Student {
        private int studentId;
        private string studentName;
        private int age;
        private string course;

        public Student(int id, string name, int age, string course)
        {
            studentId = id;
            studentName = name;
            this.age = age;
            this.course = course;
        }
        public void DisplayStudent()
        {
            Console.WriteLine("\n----- Student Details -----");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Course       : " + course);
        }

        public void UpdateCourse(string newCourse)
        {
            course = newCourse;
            Console.WriteLine("Course Updated Successfully!");

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Student Admission Management System =====");


            Console.Write("Enter Student ID: "); 
            int id = Convert.ToInt32(Console.ReadLine()); 
            
            Console.Write("Enter Student Name: "); 
            string name = Console.ReadLine(); 
            
            Console.Write("Enter Age: "); 
            int age = Convert.ToInt32(Console.ReadLine()); 

            Console.Write("Enter Course: "); 
            string course = Console.ReadLine();

              
               Student student1 = new Student(id, name, age, course);             
            
               student1.DisplayStudent();                    
                
               Console.Write("\nEnter New Course: ");             
               string newCourse = Console.ReadLine();              
            
               student1.UpdateCourse(newCourse);                     
               student1.DisplayStudent();
                Console.ReadKey();

        }    
    }
}  





































