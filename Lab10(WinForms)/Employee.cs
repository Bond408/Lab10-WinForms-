using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Lab10_WinForms_
{
    public class Employee
    {
        private string _fullName;
        private string _login;
        private string _password;

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ФИО не может быть пустым");
                _fullName = value;
            }
        }

        public string Position { get; set; }
        public string Faculty { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }

        public string Login
        {
            get => _login;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Логин не может быть пустым");
                _login = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (!ValidatePassword(value))
                    throw new ArgumentException(
                        "Пароль должен содержать не менее 8 символов, включать цифры, " +
                        "заглавные буквы и специальные символы."
                    );
                _password = value;
            }
        }


        public string AuthCode { get; set; }
        public string KeyFileCode { get; set; }

        private bool ValidatePassword(string password)
        {
            if (password.Length < 8 || password.Contains(" ")) return false;
            bool hasUpper = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            return hasUpper && hasDigit && hasSpecial;
        }

        public void SaveToFile()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees");
            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, $"{Login}.txt");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine($"ФИО: {_fullName}");
                writer.WriteLine($"Должность: {Position}");
                writer.WriteLine($"Факультет: {Faculty}");
                writer.WriteLine($"Пол: {Gender}");
                writer.WriteLine($"Дата рождения: {BirthDate:dd.MM.yyyy}");
                writer.WriteLine($"Логин: {Login}");
                writer.WriteLine($"Пароль: {Password}");
                writer.WriteLine($"Код авторизации: {AuthCode}");
                writer.WriteLine($"Файл-ключ: {KeyFileCode}");
            }
        }

        // Методы авторизации
        public bool CheckByLogin(string login, string password) => Login == login && Password == password;
        public bool CheckByCode(string code) => AuthCode == code;
        public bool CheckByKeyFile(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            string fileCode = File.ReadAllText(filePath).Trim();
            return fileCode == KeyFileCode;
        }
    }
}
