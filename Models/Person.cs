using System;

namespace HospitalManagementSystem.Models
{
    public abstract class Person
    {
        private string _id;
        private string _firstName;
        private string _lastName;

        public string Id 
        { 
            get { return _id; } 
            set { _id = value; } 
        }

        public string FirstName 
        { 
            get { return _firstName; } 
            set { _firstName = value; } 
        }

        public string LastName 
        { 
            get { return _lastName; } 
            set { _lastName = value; } 
        }
        public string FullName => $"{FirstName} {LastName}";

        public string Phone { get; set; }
        public Person() { }
        public Person(string id, string firstName, string lastName, string phone)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
        }
        public virtual string DisplayInfo()
        {
            return $"Kimlik No: {Id}, İsim: {FullName}, Telefon: {Phone}";
        }
    }
}
