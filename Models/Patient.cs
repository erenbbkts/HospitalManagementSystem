using System;

namespace HospitalManagementSystem.Models
{
    public class Patient : Person
    {
        public DateTime DateOfBirth { get; set; }
        public string BloodType { get; set; }
        public string Address { get; set; }
        public Patient() { }

        public Patient(string id, string firstName, string lastName, string phone, DateTime dob, string bloodType, string address) 
            : base(id, firstName, lastName, phone)
        {
            DateOfBirth = dob;
            BloodType = bloodType;
            Address = address;
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $", Doğum Tarihi: {DateOfBirth.ToShortDateString()}, Kan Grubu: {BloodType}";
        }
    }
}
