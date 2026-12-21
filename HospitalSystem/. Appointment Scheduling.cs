using System;
using System.Collections.Generic;

namespace Hospital
{
    class Appointment
    {
        public Queue<Patient> patient = new Queue<Patient>(4);
        public Queue<Doctor> Doctor = new Queue<Doctor>(4);





        // method to add a patient appointment with a doctor on a specific date.
        public void add(Patient patient, Doctor doctor, string date)
        {


            if (doctor.isavaible = true)
            {
                Console.WriteLine($"{patient.Name} is successfully assigned to {doctor.Name} ");
            }
            else
            {
                Console.WriteLine($"{patient.Name} is doesnt  assigned to {doctor.Name} ");
            }

            patient.withwho = doctor.Name;  // assign the doctors name to the patient's 'withwho' property



            this.patient.Enqueue(patient);  // add the patient to the appointment queue.

            Doctor.Enqueue(doctor);

        }

        // method to cancel a patient appointment.
        public void cancel(Patient patient)
        {
      
         
                Console.WriteLine("patient appointment canceled successfully.");
                this.patient.Dequeue();  // remove the patient from the appointment qu.
           
        }
       


        int price = 0;
        public void Price(Patient patient)
        {
            if (patient.Age > 18)
            {

                price = 100;

                Console.WriteLine("price is " + price);

            }
            else if (patient.Age > 15)
            {

                price = 200;
                Console.WriteLine("price is" + price);
            }
        }
    }

}
