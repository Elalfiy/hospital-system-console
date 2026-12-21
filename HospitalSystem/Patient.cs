using System;

namespace Hospital
{
    internal class Patient
    {

        public string Name;
        public int Age;
        public string Gender;
        public string medicalhistory;
        public string contactinformation;
        public bool isavaible;
        public string withwho;

        //make constracor to can create new patient object
        public Patient(string Name, int Age, string gender, string medicalhistory, string contactinformation)
        {
            this.Name = Name;
            this.Age = Age;
            this.Gender = gender;
            this.medicalhistory = medicalhistory;
            this.contactinformation = contactinformation;

        }

        //  display the patient record with a specific doctor.
        public void displayrecord(Doctor doctor)
        {
            if (doctor.isavaible==false)
            {
                Console.WriteLine($"patient {Name} is with doctor {doctor.Name}");

            }


        }

        // print detailed info about the patient.
        public void printifo()
        {

            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Gender: {Gender}");
            Console.WriteLine($"medicalhistory: {medicalhistory}");
            Console.WriteLine($"contactinformation: {contactinformation}");

        }
           

    }
}
