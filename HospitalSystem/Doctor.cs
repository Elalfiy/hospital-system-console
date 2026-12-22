using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Hospital
{
    internal class Doctor
    {
        public Patient patient;
        public string Name;
        public string specialization;
        public string ContactInformation;
        public string schedule;
        public bool isavaible;


        public Doctor(string Name, string specialization, string Contactinformation, bool isavaible)
        {
            this.Name = Name;
            this.specialization = specialization;
            this.ContactInformation = Contactinformation;
            this.isavaible = isavaible;
        }

                    // appointments
        public void manageappointments(Patient patient)
        {
            Console.WriteLine($"Doctor {Name} with Patient {patient.Name} ");
        }
             // show patient data
        public void Printinfo(Patient patient)
        {
            Console.WriteLine(Name);
            patient.printifo();
        }
       
    }
}
