using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Data;

namespace HospitalManagementSystem.Services
{
    public class HospitalManager
    {
        private DatabaseManager _dbManager;

        public List<Patient> Patients { get; private set; }
        public List<Doctor> Doctors { get; private set; }
        public List<Appointment> Appointments { get; private set; }

        public List<string> Beds { get; private set; } = new List<string> { "Oda 101 - Boş", "Oda 102 - Dolu (Ahmet Yılmaz)" };
        public List<string> Emergencies { get; private set; } = new List<string> { "Acil - Kırık Kol", "Acil - Yüksek Ateş" };
        public List<string> Bills { get; private set; } = new List<string> { "Fatura #001 - 1500 TL (Ödendi)", "Fatura #002 - 450 TL (Bekliyor)" };

        public HospitalManager()
        {
            _dbManager = new DatabaseManager();
            LoadData();
            InitializeMockData();
        }

        private void LoadData()
        {
            Patients = _dbManager.LoadPatients();
            Doctors = _dbManager.LoadDoctors();
            Appointments = _dbManager.LoadAppointments();
        }

        private void InitializeMockData()
        {
            if (Doctors.Count == 0)
            {
                AddDoctor(new Doctor("1001", "Ahmet", "Yılmaz", "5551112233", "Kardiyoloji", "101"));
                AddDoctor(new Doctor("1002", "Ayşe", "Kaya", "5552223344", "Nöroloji", "201"));
                AddDoctor(new Doctor("1003", "Mehmet", "Demir", "5553334455", "Dahiliye", "301"));
            }
        }
        public void AddPatient(Patient patient)
        {
            if (Patients.Any(p => p.Id == patient.Id))
                throw new Exception("Bu TC Kimlik numarasıyla daha önce kayıt yapılmış.");
            
            Patients.Add(patient);
            _dbManager.SavePatients(Patients);
        }

        public void AddDoctor(Doctor doctor)
        {
            Doctors.Add(doctor);
            _dbManager.SaveDoctors(Doctors);
        }

        public void CreateAppointment(Appointment appointment)
        {
            if (appointment.AppointmentDate < DateTime.Now)
                throw new Exception("Geçmiş bir tarihe randevu oluşturulamaz.");
            bool isConflict = Appointments.Any(a => 
                a.DoctorId == appointment.DoctorId && 
                a.Status == "Aktif" &&
                Math.Abs((a.AppointmentDate - appointment.AppointmentDate).TotalMinutes) < 30);
            
            if (isConflict)
                throw new Exception("Doktorun bu saatte başka bir randevusu bulunmaktadır.");

            Appointments.Add(appointment);
            _dbManager.SaveAppointments(Appointments);
        }
        public void UpdatePatient(Patient updatedPatient)
        {
            var existing = Patients.FirstOrDefault(p => p.Id == updatedPatient.Id);
            if (existing != null)
            {
                existing.FirstName = updatedPatient.FirstName;
                existing.LastName = updatedPatient.LastName;
                existing.Phone = updatedPatient.Phone;
                existing.DateOfBirth = updatedPatient.DateOfBirth;
                existing.BloodType = updatedPatient.BloodType;
                existing.Address = updatedPatient.Address;
                _dbManager.SavePatients(Patients);
            }
            else
            {
                throw new Exception("Güncellenecek hasta bulunamadı.");
            }
        }
        public void DeletePatient(string patientId)
        {
            var patient = Patients.FirstOrDefault(p => p.Id == patientId);
            if (patient != null)
            {
                Patients.Remove(patient);
                _dbManager.SavePatients(Patients);
            }
        }
        public List<Patient> SearchPatients(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return Patients;
            
            return Patients.Where(p => 
                p.Id.Contains(keyword) || 
                p.FullName.ToLower().Contains(keyword.ToLower()) ||
                p.Phone.Contains(keyword)
            ).ToList();
        }
        
        public int GetTotalActiveAppointments()
        {
            return Appointments.Count(a => a.Status == "Aktif");
        }
    }
}
