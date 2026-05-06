using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyclinicSimulation
{
    // Класс "Пациент"
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PolicyNumber { get; set; }
        public string Symptoms { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }   // рецепт
        public string Referral { get; set; }       // направление
        public bool IsExamined { get; set; }       // прошел ли осмотр

        public Patient(int id, string fullName, string policyNumber, string symptoms)
        {
            Id = id;
            FullName = fullName;
            PolicyNumber = policyNumber;
            Symptoms = symptoms;
            Diagnosis = "";
            Prescription = "";
            Referral = "";
            IsExamined = false;
        }

        public override string ToString()
        {
            return $"{Id}. {FullName} (Полис: {PolicyNumber})";
        }
    }

    // Класс "Врач"
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Doctor(int id, string name, string spec)
        {
            Id = id;
            Name = name;
            Specialization = spec;
        }

        public void ExaminePatient(Patient patient)
        {
            Console.WriteLine($"\nДоктор {Name} ({Specialization}) осматривает пациента {patient.FullName}");
            Console.WriteLine($"Жалобы: {patient.Symptoms}");
            // Симуляция диагноза
            patient.Diagnosis = "Острая респираторная инфекция (симуляция)";
            patient.IsExamined = true;
            Console.WriteLine($"Диагноз: {patient.Diagnosis}");
        }

        public void WritePrescription(Patient patient)
        {
            if (!patient.IsExamined)
            {
                Console.WriteLine("Сначала необходимо провести осмотр!");
                return;
            }
            Console.Write("Введите название лекарства: ");
            string drug = Console.ReadLine();
            patient.Prescription = drug;
            Console.WriteLine($"Рецепт на {drug} выписан.");
        }

        public void WriteReferral(Patient patient)
        {
            if (!patient.IsExamined)
            {
                Console.WriteLine("Сначала необходимо провести осмотр!");
                return;
            }
            Console.Write("Введите вид обследования (анализ крови, УЗИ и т.п.): ");
            string exam = Console.ReadLine();
            patient.Referral = exam;
            Console.WriteLine($"Направление на {exam} выдано.");
        }
    }

    // Класс "Запись на приём"
    public class Appointment
    {
        public int Id { get; set; }
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime DateTime { get; set; }
        public bool IsCompleted { get; set; }

        public Appointment(int id, Patient patient, Doctor doctor, DateTime dateTime)
        {
            Id = id;
            Patient = patient;
            Doctor = doctor;
            DateTime = dateTime;
            IsCompleted = false;
        }

        public string GetTicket()
        {
            return $"ТАЛОН №{Id}\nПациент: {Patient.FullName}\nВрач: {Doctor.Name} ({Doctor.Specialization})\nДата и время: {DateTime:dd.MM.yyyy HH:mm}\n";
        }
    }

    // Главная система поликлиники
    public class PolyclinicSystem
    {
        private List<Patient> patients = new List<Patient>();
        private List<Doctor> doctors = new List<Doctor>();
        private List<Appointment> appointments = new List<Appointment>();
        private int nextPatientId = 1;
        private int nextAppointmentId = 1;

        public PolyclinicSystem()
        {
            // Инициализация врачей
            doctors.Add(new Doctor(1, "Иванова Анна Петровна", "Терапевт"));
            doctors.Add(new Doctor(2, "Смирнов Олег Викторович", "Кардиолог"));
            doctors.Add(new Doctor(3, "Кузнецова Елена Дмитриевна", "Офтальмолог"));

            // Несколько тестовых пациентов для демонстрации
            patients.Add(new Patient(nextPatientId++, "Петров Иван Сергеевич", "123-456-789", "Кашель, насморк"));
            patients.Add(new Patient(nextPatientId++, "Сидорова Мария Алексеевна", "987-654-321", "Головная боль"));
        }

        public void Run()
        {
            Console.WriteLine("Добро пожаловать в систему поликлиники!");
            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        RegisterPatient();
                        break;
                    case "2":
                        ShowTicket();
                        break;
                    case "3":
                        PerformExamination();
                        break;
                    case "4":
                        IssuePrescriptionOrReferral();
                        break;
                    case "5":
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("        ПОЛИКЛИНИКА - ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("1. Записаться на приём (регистратура)");
            Console.WriteLine("2. Посмотреть талон");
            Console.WriteLine("3. Пройти осмотр у врача");
            Console.WriteLine("4. Выписать рецепт / направление");
            Console.WriteLine("5. Выход");
            Console.Write("Ваш выбор: ");
        }

        private void RegisterPatient()
        {
            Console.WriteLine("\n--- ЗАПИСЬ НА ПРИЁМ ---");
            Console.Write("Фамилия и имя: ");
            string fio = Console.ReadLine();
            Console.Write("Номер полиса: ");
            string policy = Console.ReadLine();
            Console.Write("Жалобы: ");
            string symptoms = Console.ReadLine();

            // Создаём пациента
            Patient newPatient = new Patient(nextPatientId++, fio, policy, symptoms);
            patients.Add(newPatient);

            // Выбор врача
            Console.WriteLine("\nВыберите врача:");
            for (int i = 0; i < doctors.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {doctors[i].Name} ({doctors[i].Specialization})");
            }
            int docChoice;
            while (!int.TryParse(Console.ReadLine(), out docChoice) || docChoice < 1 || docChoice > doctors.Count)
            {
                Console.Write("Некорректный ввод. Выберите номер из списка: ");
            }
            Doctor selectedDoctor = doctors[docChoice - 1];

            // Выбор даты (упрощённо – завтра в 10:00)
            DateTime appointmentDate = DateTime.Today.AddDays(1).AddHours(10);
            Console.WriteLine($"\nДата приёма установлена на {appointmentDate:dd.MM.yyyy HH:mm}");

            Appointment newAppointment = new Appointment(nextAppointmentId++, newPatient, selectedDoctor, appointmentDate);
            appointments.Add(newAppointment);

            Console.WriteLine($"\nПациент {fio} успешно записан к {selectedDoctor.Name} на {appointmentDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Номер талона: {newAppointment.Id}");
        }

        private void ShowTicket()
        {
            Console.WriteLine("\n--- ПРОСМОТР ТАЛОНА ---");
            Console.Write("Введите ID талона (или 0 для всех своих): ");
            if (!int.TryParse(Console.ReadLine(), out int ticketId))
            {
                Console.WriteLine("Неверный идентификатор.");
                return;
            }

            if (ticketId == 0)
            {
                Console.Write("Введите фамилию пациента для поиска: ");
                string name = Console.ReadLine();
                var patientAppointments = appointments.Where(a => a.Patient.FullName.Contains(name)).ToList();
                if (patientAppointments.Count == 0)
                    Console.WriteLine("Талоны не найдены.");
                else
                    foreach (var app in patientAppointments)
                        Console.WriteLine(app.GetTicket());
            }
            else
            {
                var appointment = appointments.FirstOrDefault(a => a.Id == ticketId);
                if (appointment == null)
                    Console.WriteLine("Талон не найден.");
                else
                    Console.WriteLine(appointment.GetTicket());
            }
        }

        private void PerformExamination()
        {
            Console.WriteLine("\n--- ОСМОТР ПАЦИЕНТА ---");
            Console.Write("Введите ID талона для прохождения приёма: ");
            if (!int.TryParse(Console.ReadLine(), out int appId))
            {
                Console.WriteLine("Неверный ID.");
                return;
            }
            var appointment = appointments.FirstOrDefault(a => a.Id == appId);
            if (appointment == null)
            {
                Console.WriteLine("Талон не найден.");
                return;
            }
            if (appointment.IsCompleted)
            {
                Console.WriteLine("Этот приём уже завершён.");
                return;
            }

            Doctor doc = appointment.Doctor;
            Patient pat = appointment.Patient;
            doc.ExaminePatient(pat);
            appointment.IsCompleted = true;
        }

        private void IssuePrescriptionOrReferral()
        {
            Console.WriteLine("\n--- ВЫПИСАТЬ РЕЦЕПТ ИЛИ НАПРАВЛЕНИЕ ---");
            Console.Write("Введите ID талона: ");
            if (!int.TryParse(Console.ReadLine(), out int appId))
            {
                Console.WriteLine("Неверный ID.");
                return;
            }
            var appointment = appointments.FirstOrDefault(a => a.Id == appId);
            if (appointment == null)
            {
                Console.WriteLine("Талон не найден.");
                return;
            }
            Patient pat = appointment.Patient;
            if (!pat.IsExamined)
            {
                Console.WriteLine("Сначала пациент должен быть осмотрен (используйте пункт 3 меню).");
                return;
            }

            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Выписать рецепт");
            Console.WriteLine("2. Выписать направление");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                appointment.Doctor.WritePrescription(pat);
                Console.WriteLine($"Рецепт: {pat.Prescription}");
            }
            else if (choice == "2")
            {
                appointment.Doctor.WriteReferral(pat);
                Console.WriteLine($"Направление: {pat.Referral}");
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PolyclinicSystem system = new PolyclinicSystem();
            system.Run();
        }
    }
}