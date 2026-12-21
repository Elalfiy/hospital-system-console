using System;
using System.Data.SqlTypes;
using System.Xml.Linq;

namespace Hospital
{
    internal class Program
    {
        static void Main()
        {
            try
            {
                Appointment Appoint = new Appointment();  // Create a new appointment instance.

                // input patient details.
                Console.Write("Enter patient's name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Age: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Choose gender (female/male): ");
                string gender = Console.ReadLine();

                Console.Write("Enter your medical history: ");
                string medicalHistory = Console.ReadLine();

                Console.Write("Contact information (phone, email): ");
                string contactInformation = Console.ReadLine();

               
                Console.WriteLine("Choose the doctor from this list:");
                Console.WriteLine("1. Dr youssef (Dentist)");
                Console.WriteLine("2. Dr alfiy (Programmer)");
                Console.WriteLine("3. Dr ibrham (Plamer)");

                Console.Write("Enter your choice (1, 2, or 3): ");
                int answer = int.Parse(Console.ReadLine());

                string schedule;

                // depending on user choice  a specific doctor instance is created. 
                
                if (answer == 1)
                {
                    Doctor doctor1 = new Doctor("youssef", "Dentist", "Phone: 01000000001", true  );
                    Console.WriteLine("Enter schedule: ");
                    schedule = Console.ReadLine();
                    // add patients appointment with dr. youssef.

                   if (doctor1 == null) {
                        Console.WriteLine(  "cant  appointment with doctor because is null");

                    }

                    Patient p1 = new Patient(name, age, gender, medicalHistory, contactInformation);
                    Appoint.add(p1, doctor1,schedule);
                    Appoint.Price(p1);
                    
              
                    doctor1.manageappointments(p1);
                    doctor1.Printinfo(p1);


                    Console.WriteLine("appointment added successfully with dr. youssef.");
                }
                else if (answer == 2)
                {
                    Doctor doctor2 = new Doctor("alfiy", "Programmer", "Phone: 01000000002", false);
                    Console.WriteLine("Enter schedule: ");
                    schedule = Console.ReadLine();

                  Patient p2=new Patient(name, age, gender,medicalHistory, contactInformation);
                    Appoint.add(p2, doctor2,schedule);
                    Appoint.Price(p2);
                    Console.WriteLine("-------------");
                    doctor2.Printinfo(p2);
                    doctor2.manageappointments(p2);

                
                    

                    Console.WriteLine("Dr. alfiy is not available now.");
                }
                else if (answer == 3)
                {
                    Doctor doctor3 = new Doctor("ibrham", "Plamer", "Phone: 01000000003", true);
                    Console.WriteLine("Enter schedule: ");
                    schedule = Console.ReadLine();

                    Patient p3=new Patient(name, age, gender, medicalHistory, contactInformation);
                    Appoint.add(p3 , doctor3,schedule);
                    Appoint.Price(p3);
                    
                    doctor3.Printinfo(p3);
                   
                    
                    Console.WriteLine("appointment added successfully with Dr. ibrham.");
                }
                else
                {
                    
                    Console.WriteLine("invalid choice. Please enter 1, 2, 3.");
                }

                // Exception handling for invalid input or unexpected errors.
            }
            catch (FormatException)
            {
                Console.WriteLine("invalid input. Please enter a valid integer.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error occurred: {ex.Message}");
            }
        }
    }
}
