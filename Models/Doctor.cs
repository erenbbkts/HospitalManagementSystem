using System;

namespace HospitalManagementSystem.Models
{
    public class Doctor : Person
    {
        public string Specialization { get; set; }
        public string RoomNumber { get; set; }
        public Doctor() { }

        public Doctor(string id, string firstName, string lastName, string phone, string specialization, string roomNumber) 
            : base(id, firstName, lastName, phone)
        {
            Specialization = specialization;
            RoomNumber = roomNumber;
        }
        public override string DisplayInfo()
        {
            return $"[Dr. {FullName}] - Uzmanlık: {Specialization}, Oda: {RoomNumber}";
        }
    }
}
