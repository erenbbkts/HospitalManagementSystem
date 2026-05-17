using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data
{
    public class DatabaseManager
    {
        private readonly string _patientsFile = "patients.json";
        private readonly string _doctorsFile = "doctors.json";
        private readonly string _appointmentsFile = "appointments.json";

        public void SavePatients(List<Patient> patients)
        {
            string json = JsonSerializer.Serialize(patients);
            File.WriteAllText(_patientsFile, json);
        }

        public List<Patient> LoadPatients()
        {
            if (!File.Exists(_patientsFile)) return new List<Patient>();
            string json = File.ReadAllText(_patientsFile);
            return string.IsNullOrEmpty(json) ? new List<Patient>() : JsonSerializer.Deserialize<List<Patient>>(json);
        }

        public void SaveDoctors(List<Doctor> doctors)
        {
            string json = JsonSerializer.Serialize(doctors);
            File.WriteAllText(_doctorsFile, json);
        }

        public List<Doctor> LoadDoctors()
        {
            if (!File.Exists(_doctorsFile)) return new List<Doctor>();
            string json = File.ReadAllText(_doctorsFile);
            return string.IsNullOrEmpty(json) ? new List<Doctor>() : JsonSerializer.Deserialize<List<Doctor>>(json);
        }

        public void SaveAppointments(List<Appointment> appointments)
        {
            string json = JsonSerializer.Serialize(appointments);
            File.WriteAllText(_appointmentsFile, json);
        }

        public List<Appointment> LoadAppointments()
        {
            if (!File.Exists(_appointmentsFile)) return new List<Appointment>();
            string json = File.ReadAllText(_appointmentsFile);
            return string.IsNullOrEmpty(json) ? new List<Appointment>() : JsonSerializer.Deserialize<List<Appointment>>(json);
        }
    }
}
