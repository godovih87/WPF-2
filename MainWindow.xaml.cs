using System.ComponentModel;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Prak_7_Godovih
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private bool isLogin = false;

        private string registrationPassword = "";
        private string confirmPasswordText = "";
        private string loginPasswordText = "";

        public Doctor DoctorVhod => (Doctor)Resources["DoctorVhod"];
        public Patient PacientAllInformation => (Patient)Resources["PacientAllInformation"];

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            UpdateSystemInfo();
        }

        private int _searchPatientId = 0;
        public int SearchPatientId
        {
            get => _searchPatientId;
            set
            {
                if (_searchPatientId != value)
                {
                    _searchPatientId = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _loginDoctorId = 0;
        public int LoginDoctorId
        {
            get => _loginDoctorId;
            set
            {
                if (_loginDoctorId != value)
                {
                    _loginDoctorId = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _doctorsCount;
        public int DoctorsCount
        {
            get => _doctorsCount;
            set
            {
                if (_doctorsCount != value)
                {
                    _doctorsCount = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _patientsCount;
        public int PatientsCount
        {
            get => _patientsCount;
            set
            {
                if (_patientsCount != value)
                {
                    _patientsCount = value;
                    OnPropertyChanged();
                }
            }
        }

        private void RegistrationPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            registrationPassword = ((PasswordBox)sender).Password;
        }

        private void ConfirmPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            confirmPasswordText = ((PasswordBox)sender).Password;
        }

        private void LoginPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            loginPasswordText = ((PasswordBox)sender).Password;
        }

        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(registrationPassword))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (registrationPassword != confirmPasswordText)
            {
                MessageBox.Show("Пароли не совпадают");
                confirmPasswordText = "";
                OnPropertyChanged(nameof(confirmPasswordText));
                return;
            }

            int idDoc = GenerateDoctorId();
            DoctorVhod.Id = idDoc;
            DoctorVhod.Password = registrationPassword;
            SaveDoctorToFile(DoctorVhod);
            UpdateSystemInfo();
            MessageBox.Show($"Пользователь зарегистрирован с ID: {DoctorVhod.Id}");
        }

        private void EntranceButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctorFromFile(LoginDoctorId);
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLogin) LoadPatientFromFile(SearchPatientId);
        }

        private void PatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLogin)
            {
                PacientAllInformation.LastDoctor = DoctorVhod.Id;
                PacientAllInformation.LastAppointment = DateOnly.FromDateTime(DateTime.Now);

                SavePatientToFile(PacientAllInformation);
                UpdateSystemInfo();
                MessageBox.Show($"Прием сохранен");
            }
        }

        private void AddPatButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLogin)
            {
                int idPat = GeneratePatientId();
                PacientAllInformation.Id = idPat;
                SavePatientToFile(PacientAllInformation);
                UpdateSystemInfo();
                MessageBox.Show($"Пациент зарегистрирован с ID: {PacientAllInformation.Id}");
            }
        }

        private void ApplyEditPatButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLogin)
            {
                SavePatientToFile(PacientAllInformation);
                MessageBox.Show($"Данные пациента изменены");
            }
        }

        private int GenerateDoctorId()
        {
            Random rnd = new Random();
            int maxAttempts = 1000;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                int newId = rnd.Next(10000, 99999);
                string fileName = $"D_{newId}.json";

                if (!File.Exists(fileName))
                {
                    return newId;
                }

                attempts++;
            }
            throw new InvalidOperationException("Не удалось сгенерировать уникальный ID доктора");
        }

        private int GeneratePatientId()
        {
            Random rnd = new Random();
            int maxAttempts = 10000;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                int newId = rnd.Next(1000000, 9999999);
                string fileName = $"P_{newId}.json";

                if (!File.Exists(fileName))
                {
                    return newId;
                }

                attempts++;
            }
            throw new InvalidOperationException("Не удалось сгенерировать уникальный ID пациента");
        }

        private void SaveDoctorToFile(Doctor doctor)
        {
            string fileName = $"D_{doctor.Id}.json";
            string jsonString = JsonSerializer.Serialize(doctor, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fileName, jsonString);
            UpdateSystemInfo();
        }

        private void SavePatientToFile(Patient patient)
        {
            string fileName = $"P_{patient.Id}.json";
            string jsonString = JsonSerializer.Serialize(patient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fileName, jsonString);
            UpdateSystemInfo();
        }

        private void LoadPatientFromFile(int patientId)
        {
            string fileName = $"P_{patientId}.json";
            if (File.Exists(fileName))
            {
                string jsonString = File.ReadAllText(fileName);
                Patient loadedPatient = JsonSerializer.Deserialize<Patient>(jsonString);
                if (loadedPatient != null)
                {
                    PacientAllInformation.Id = loadedPatient.Id;
                    PacientAllInformation.Name = loadedPatient.Name;
                    PacientAllInformation.LastName = loadedPatient.LastName;
                    PacientAllInformation.MiddleName = loadedPatient.MiddleName;
                    PacientAllInformation.Birthday = loadedPatient.Birthday;
                    PacientAllInformation.LastAppointment = loadedPatient.LastAppointment;
                    PacientAllInformation.LastDoctor = loadedPatient.LastDoctor;
                    PacientAllInformation.Diagnosis = loadedPatient.Diagnosis;
                    PacientAllInformation.Recomendations = loadedPatient.Recomendations;
                }

                MessageBox.Show($"Пациент {patientId} загружен");
            }
            else
            {
                MessageBox.Show("Пациент не найден");
            }
        }

        private void LoadDoctorFromFile(int doctorId)
        {
            string fileName = $"D_{doctorId}.json";
            if (File.Exists(fileName))
            {
                string jsonString = File.ReadAllText(fileName);
                Doctor loadedDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);
                if (loadedDoctor.Password == loginPasswordText)
                {
                    DoctorVhod.Id = loadedDoctor.Id;
                    DoctorVhod.Name = loadedDoctor.Name;
                    DoctorVhod.LastName = loadedDoctor.LastName;
                    DoctorVhod.MiddleName = loadedDoctor.MiddleName;
                    DoctorVhod.Specification = loadedDoctor.Specification;
                    DoctorVhod.Password = loadedDoctor.Password;
                    isLogin = true;
                    MessageBox.Show($"Пользователь {doctorId} загружен");
                }
                else
                {
                    MessageBox.Show($"Неверный пароль");
                }
            }
            else
            {
                MessageBox.Show("Пользователь не найден");
            }
        }

        private void UpdateSystemInfo()
        {
            var doctorFiles = Directory.GetFiles(".", "D_*.json");
            var patientFiles = Directory.GetFiles(".", "P_*.json");
            DoctorsCount = doctorFiles.Length;
            PatientsCount = patientFiles.Length;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}